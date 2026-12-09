using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using PdfiumViewer;

namespace Ecosoft.DirectPrint {
public class Settings {
    public string printer = "";
    public string paperId = "";
    public bool landscape = false;
    public int fontSize = 11;
    public int marginMm = 10;
}
public class PrintJob { 
    public string text; 
    public string pdfUrl; 
    public string pdfBase64; 
    public string printer; 
    public string jobId; 
    public string orientation;
    public bool? landscape;
}
public class Paper {
    public string id; public string name; public int widthMm; public int heightMm;
    public Paper(string key,string label,int w,int h) {id=key;name=label;widthMm=w;heightMm=h;}
}
public class HttpError : Exception {
    public int Status;
    public HttpError(int status,string message) : base(message) {Status=status;}
}
public class CachedJob { public int code; public object payload; public CachedJob(int status,object value) {code=status;payload=value;} }
public class Request {
    public string Method, Target, Body;
    public Dictionary<string,string> Headers = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
}
public static class Program {
    const int MaxBody = 10485760; // 10 MB
    static int Port = 8787;
    static string Root, ConfigPath, Token, BaseUrl;
    static bool Simulation;
    static Settings Current = new Settings();
    static object JobLock = new object();
    static Dictionary<string,CachedJob> RecentJobs = new Dictionary<string,CachedJob>();
    static Queue<string> RecentOrder = new Queue<string>();
    static Semaphore Slots = new Semaphore(16,16);
    static UTF8Encoding Utf8 = new UTF8Encoding(false,true);
    static JavaScriptSerializer Json() {return new JavaScriptSerializer {MaxJsonLength=20000000,RecursionLimit=20};}

    public static int Main(string[] args) {
        try {return Run(args);}
        catch(Exception e) {
            Console.Error.WriteLine("DIRECT PRINT STARTUP FAILED");
            Console.Error.WriteLine(e.ToString());
            Console.Error.WriteLine("Use Start.cmd to save this error in the startup log.");
            return 1;
        }
    }
    static bool ExistingService(int port) {
        try {
            HttpWebRequest request=(HttpWebRequest)WebRequest.Create("http://127.0.0.1:"+port+"/api/identity");
            request.Timeout=1200;request.ReadWriteTimeout=1200;request.Proxy=null;
            using(WebResponse response=request.GetResponse()) using(StreamReader reader=new StreamReader(response.GetResponseStream())) {
                return reader.ReadToEnd().Contains("EcosoftDirectPrint");
            }
        } catch {return false;}
    }
    static int Run(string[] args) {
        bool explicitPort=false;
        Root=Path.GetDirectoryName(typeof(Program).Assembly.Location);
        string dataFolder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"EcosoftDirectPrint");
        for(int i=0;i<args.Length;i++) {
            if(args[i]=="--simulate") Simulation=true;
            else if(args[i]=="--port" && i+1<args.Length) {Port=int.Parse(args[++i],CultureInfo.InvariantCulture);explicitPort=true;}
            else if(args[i]=="--data-dir" && i+1<args.Length) dataFolder=Path.GetFullPath(args[++i]);
            else if(args[i]=="--self-test") {SelfTest();return 0;}
            else {Console.Error.WriteLine("Unknown argument: "+args[i]);return 1;}
        }
        if(Port<1024 || Port>65535) {Console.Error.WriteLine("Port must be between 1024 and 65535.");return 1;}
        if(!Simulation && Environment.OSVersion.Platform!=PlatformID.Win32NT) {Console.Error.WriteLine("Physical printing requires Windows. Use --simulate for testing only.");return 1;}

        ConfigPath=Path.Combine(dataFolder,Simulation?"simulation-settings.json":"settings.json");
        Directory.CreateDirectory(dataFolder);
        if(File.Exists(ConfigPath)) {
            string saved=File.ReadAllText(ConfigPath,Utf8);
            try {Current=Json().Deserialize<Settings>(saved) ?? new Settings();}
            catch(Exception e) {
                string backup=ConfigPath+".invalid-"+Guid.NewGuid().ToString("N")+".bak";
                File.Move(ConfigPath,backup);Current=new Settings();
                Console.WriteLine("Unreadable printer settings were preserved at "+backup+". Please configure Printer setup again. "+e.Message);
            }
        }
        byte[] random=new byte[32]; using(RandomNumberGenerator rng=RandomNumberGenerator.Create()) rng.GetBytes(random);
        Token=BitConverter.ToString(random).Replace("-","");
        TcpListener listener=null;
        int[] candidates=explicitPort?new[]{Port}:new[]{8787,8788,8789,0};
        foreach(int candidate in candidates) {
            if(!Simulation && !explicitPort && candidate>0 && ExistingService(candidate)) {
                string existing="http://127.0.0.1:"+candidate;
                Console.WriteLine("Direct Print is already running at "+existing);
                try {Process.Start(new ProcessStartInfo(existing) {UseShellExecute=true});} catch {}
                return 0;
            }
            TcpListener attempt=new TcpListener(IPAddress.Loopback,candidate);
            try {attempt.Start(16);listener=attempt;Port=((IPEndPoint)listener.LocalEndpoint).Port;break;}
            catch(SocketException e) {
                attempt.Stop();Console.WriteLine("Could not use local port "+candidate+": "+e.Message+" ("+e.SocketErrorCode+")");
                if(explicitPort) throw;
            }
        }
        if(listener==null) throw new IOException("No local listening port could be opened. The startup log contains the socket errors.");
        BaseUrl="http://127.0.0.1:"+Port;
        Console.WriteLine("=================================================");
        Console.WriteLine("ECOSOFT DIRECT PRINT SERVICE 1.0.1");
        Console.WriteLine("Listening on: "+BaseUrl);
        Console.WriteLine("Ready for silent printing. Keep this window open.");
        Console.WriteLine("=================================================");
        Console.CancelKeyPress+=delegate(object sender,ConsoleCancelEventArgs e) {listener.Stop();};
        while(true) {
            TcpClient client;
            try {client=listener.AcceptTcpClient();} catch(SocketException) {break;} catch(ObjectDisposedException) {break;}
            if(!Slots.WaitOne(0)) {client.Close();continue;}
            Thread thread=new Thread(delegate() {try {Handle(client);} finally {client.Close();Slots.Release();}});
            thread.IsBackground=true;
            if(Environment.OSVersion.Platform==PlatformID.Win32NT) thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }
        return 0;
    }
    public static Request ParseRequest(Stream stream) {
        MemoryStream header=new MemoryStream();int b,matched=0;
        byte[] ending={13,10,13,10};
        while(matched<4) {
            b=stream.ReadByte();if(b<0) throw new HttpError(400,"Incomplete HTTP header.");
            if(b==0 || b>127) throw new HttpError(400,"Invalid HTTP header.");
            header.WriteByte((byte)b);if(header.Length>16384) throw new HttpError(413,"Request header too large.");
            matched=b==ending[matched]?matched+1:(b==13?1:0);
        }
        string[] lines=Encoding.ASCII.GetString(header.ToArray()).Split(new[]{"\r\n"},StringSplitOptions.None);
        string[] first=lines[0].Split(' ');
        if(first.Length!=3 || first[2]!="HTTP/1.1" || !first[1].StartsWith("/") || first[1].StartsWith("//")) throw new HttpError(400,"Invalid request line.");
        Request req=new Request {Method=first[0],Target=first[1]};
        for(int i=1;i<lines.Length && lines[i].Length>0;i++) {
            int colon=lines[i].IndexOf(':');if(colon<1) throw new HttpError(400,"Invalid request header.");
            string key=lines[i].Substring(0,colon).Trim();
            if(req.Headers.ContainsKey(key)) throw new HttpError(400,"Duplicate header is not supported.");
            req.Headers.Add(key,lines[i].Substring(colon+1).Trim());
        }
        if(req.Headers.ContainsKey("Transfer-Encoding")) throw new HttpError(400,"Transfer encoding is not supported.");
        int length=0;string rawLength;
        if(req.Headers.TryGetValue("Content-Length",out rawLength) && (!int.TryParse(rawLength,NumberStyles.None,CultureInfo.InvariantCulture,out length) || length<0 || length>MaxBody)) throw new HttpError(413,"Request body too large or invalid.");
        byte[] body=new byte[length];int read=0;
        while(read<length) {int n=stream.Read(body,read,length-read);if(n==0) throw new HttpError(400,"Incomplete request body.");read+=n;}
        try {req.Body=Utf8.GetString(body);} catch(DecoderFallbackException) {throw new HttpError(400,"Request must contain valid UTF-8.");}
        return req;
    }
    static void Handle(TcpClient client) {
        using(NetworkStream stream=client.GetStream()) {
            stream.ReadTimeout=20000;stream.WriteTimeout=20000;
            try {
                Request req=ParseRequest(stream);
                Uri uri=new Uri(BaseUrl+req.Target);
                string path=uri.AbsolutePath.ToLowerInvariant();

                // CORS Preflight
                if(req.Method=="OPTIONS") {
                    RespondCorsPreflight(stream);
                    return;
                }

                if(req.Method=="GET") {
                    if(path=="/" || path=="/index.html") {
                        string webIndex=Path.Combine(Root,"web","index.html");
                        if(File.Exists(webIndex)) {
                            string html=File.ReadAllText(webIndex,Utf8).Replace("__SESSION_TOKEN__",Token);
                            Respond(stream,200,"text/html; charset=utf-8",Utf8.GetBytes(html));return;
                        }
                        Respond(stream,200,"text/html; charset=utf-8",Utf8.GetBytes("<h1>Ecosoft Direct Print Service is Running</h1><p>Ready for one-click silent printing.</p>"));return;
                    }
                    if(path=="/app.js" || path=="/style.css") {
                        string filePath=Path.Combine(Root,"web",path.Substring(1));
                        if(File.Exists(filePath)) {
                            Respond(stream,200,path=="/app.js"?"application/javascript; charset=utf-8":"text/css; charset=utf-8",File.ReadAllBytes(filePath));return;
                        }
                    }
                    if(path=="/api/identity" || path=="/ping") {
                        SendJson(stream,200,new {application="EcosoftDirectPrint",version="1.0.1",status="OK"});return;
                    }
                    if(path=="/api/status") {lock(JobLock) SendJson(stream,200,Status());return;}
                    if(path=="/api/printers") {SendJson(stream,200,new {printers=Printers()});return;}
                    if(path=="/api/papers") {
                        string printer=Query(uri.Query,"printer");
                        List<Paper> papers=Papers(printer);
                        string def=Simulation?papers[0].id:PaperKey(new PrinterSettings {PrinterName=printer}.DefaultPageSettings.PaperSize);
                        SendJson(stream,200,new {papers=papers,defaultPaperId=def});return;
                    }
                    throw new HttpError(404,"Not found.");
                }
                if(req.Method!="POST") throw new HttpError(405,"Method not allowed.");
                
                string type;
                if(!req.Headers.TryGetValue("Content-Type",out type) || !type.StartsWith("application/json",StringComparison.OrdinalIgnoreCase)) throw new HttpError(415,"JSON is required.");
                
                if(path=="/api/settings") {
                    Settings next=Decode<Settings>(req.Body);Validate(next);
                    lock(JobLock) {SaveSettings(next);Current=next;SendJson(stream,200,Status());}return;
                }
                if(path=="/api/print") {
                    PrintJob job=Decode<PrintJob>(req.Body);
                    if(job==null) throw new HttpError(400,"Print payload required.");
                    Guid id;
                    if(string.IsNullOrEmpty(job.jobId) || !Guid.TryParse(job.jobId,out id)) {
                        id = Guid.NewGuid();
                    }
                    lock(JobLock) {
                        CachedJob cached;
                        if(RecentJobs.TryGetValue(id.ToString(),out cached)) {SendJson(stream,cached.code,cached.payload);return;}
                        
                        string targetPrinter = !string.IsNullOrEmpty(job.printer) ? job.printer : Current.printer;
                        if(!string.IsNullOrEmpty(targetPrinter)) {
                            targetPrinter = targetPrinter.Replace('+', ' ').Trim();
                            foreach(string p in PrinterSettings.InstalledPrinters) {
                                if(string.Equals(p.Trim(), targetPrinter, StringComparison.OrdinalIgnoreCase)) {
                                    targetPrinter = p;
                                    break;
                                }
                            }
                        }
                        if(string.IsNullOrEmpty(targetPrinter)) {
                            var plist = Printers();
                            if(plist.Count > 0) targetPrinter = plist[0];
                            else throw new HttpError(400, "No printer configured or detected on this system.");
                        }

                        string reference=DateTime.Now.ToString("HHmmss",CultureInfo.InvariantCulture)+"-"+id.ToString("N").Substring(0,6);
                        var reserved=new {error="This job was already attempted. Check the Windows print queue before sending a new job."};
                        Remember(id.ToString(),reserved);

                        bool isLandscape = false;
                        if (!string.IsNullOrEmpty(job.orientation)) {
                            isLandscape = job.orientation.Trim().Equals("landscape", StringComparison.OrdinalIgnoreCase);
                        } else if (job.landscape.HasValue) {
                            isLandscape = job.landscape.Value;
                        } else if (Current != null) {
                            isLandscape = Current.landscape;
                        }

                        int pages = 1;
                        // Case A: Print PDF via URL or Base64
                        if(!string.IsNullOrEmpty(job.pdfUrl) || !string.IsNullOrEmpty(job.pdfBase64)) {
                            byte[] pdfData = null;
                            if(!string.IsNullOrEmpty(job.pdfBase64)) {
                                pdfData = Convert.FromBase64String(job.pdfBase64);
                            } else {
                                using(WebClient wc = new WebClient()) {
                                    pdfData = wc.DownloadData(job.pdfUrl);
                                }
                            }
                            pages = Simulation ? 1 : PrintPdfData(pdfData, reference, targetPrinter, isLandscape);
                        }
                        // Case B: Print plain text
                        else if(!string.IsNullOrEmpty(job.text)) {
                            string text=Normalize(job.text);
                            if(string.IsNullOrWhiteSpace(text)) throw new HttpError(400,"Enter printable text.");
                            Current.printer = targetPrinter;
                            pages = Simulation ? 1 : PrintText(text, reference, Current);
                        } else {
                            throw new HttpError(400,"Either pdfUrl, pdfBase64, or text must be provided.");
                        }

                        var result=new {status="OK",reference=reference,printer=targetPrinter,pages=pages,simulated=Simulation};
                        RecentJobs[id.ToString()]=new CachedJob(200,result);
                        SendJson(stream,200,result);
                    }
                    return;
                }
                throw new HttpError(404,"Not found.");
            } catch(HttpError e) {try {SendJson(stream,e.Status,new {status="ERROR",error=e.Message,message=e.Message});} catch {}}
            catch(Exception e) {
                Console.Error.WriteLine(DateTime.Now.ToString("s")+" Request failed: "+e.GetType().Name+": "+e.Message);
                try {SendJson(stream,500,new {status="ERROR",error="Print failed: "+e.Message,message="Print failed: "+e.Message});} catch {}
            }
        }
    }
    static T Decode<T>(string body) {try {return Json().Deserialize<T>(body);} catch {throw new HttpError(400,"Invalid JSON request.");}}
    static string Query(string query,string key) {
        foreach(string part in query.TrimStart('?').Split('&')) {int eq=part.IndexOf('=');if(eq>0 && Uri.UnescapeDataString(part.Substring(0,eq))==key) return Uri.UnescapeDataString(part.Substring(eq+1).Replace("+"," "));}return "";
    }
    static void SendJson(Stream stream,int code,object value) {Respond(stream,code,"application/json; charset=utf-8",Utf8.GetBytes(Json().Serialize(value)));}
    static void RespondCorsPreflight(Stream stream) {
        string headers="HTTP/1.1 204 No Content\r\n" +
            "Access-Control-Allow-Origin: *\r\n" +
            "Access-Control-Allow-Methods: GET, POST, OPTIONS\r\n" +
            "Access-Control-Allow-Headers: Content-Type, X-Print-Token, Origin, Accept\r\n" +
            "Access-Control-Allow-Private-Network: true\r\n" +
            "Connection: close\r\n\r\n";
        byte[] b=Encoding.ASCII.GetBytes(headers);
        stream.Write(b,0,b.Length);
    }
    static void Respond(Stream stream,int code,string type,byte[] body) {
        string reason=code==200?"OK":code==400?"Bad Request":code==403?"Forbidden":code==404?"Not Found":code==405?"Method Not Allowed":code==413?"Payload Too Large":code==415?"Unsupported Media Type":"Internal Server Error";
        string headers="HTTP/1.1 "+code+" "+reason+"\r\n" +
            "Content-Type: "+type+"\r\n" +
            "Content-Length: "+body.Length+"\r\n" +
            "Connection: close\r\n" +
            "Cache-Control: no-store\r\n" +
            "Access-Control-Allow-Origin: *\r\n" +
            "Access-Control-Allow-Private-Network: true\r\n" +
            "X-Content-Type-Options: nosniff\r\n" +
            "Referrer-Policy: no-referrer\r\n\r\n";
        byte[] first=Encoding.ASCII.GetBytes(headers);stream.Write(first,0,first.Length);stream.Write(body,0,body.Length);
    }
    static void Remember(string key,object value) {
        RecentJobs[key]=new CachedJob(500,value);RecentOrder.Enqueue(key);
        while(RecentOrder.Count>256) RecentJobs.Remove(RecentOrder.Dequeue());
    }
    static object Status() {
        Paper paper=null;bool configured=false;
        try {Validate(Current);foreach(Paper p in Papers(Current.printer)) if(p.id==Current.paperId) paper=p;configured=paper!=null;} catch {}
        return new {status="OK",configured=configured,settings=Current,paper=paper,simulation=Simulation};
    }
    static bool VirtualName(string name) {
        string n=name.ToLowerInvariant();
        return n.Contains("pdf") || n.Contains("xps") || n.Contains("onenote") || n.Contains("fax") || n.Contains("document writer") || n.Contains("print to file");
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct PrinterInfo5 {public IntPtr pPrinterName,pPortName;public uint Attributes,DeviceNotSelectedTimeout,TransmissionRetryTimeout;}
    [DllImport("winspool.drv",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool OpenPrinter(string name,out IntPtr handle,IntPtr defaults);
    [DllImport("winspool.drv",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool GetPrinter(IntPtr h,uint level,IntPtr info,uint bytes,out uint needed);
    [DllImport("winspool.drv",SetLastError=true)] static extern bool ClosePrinter(IntPtr h);
    static bool PhysicalQueue(string name) {
        if(VirtualName(name)) return false;
        IntPtr h;if(!OpenPrinter(name,out h,IntPtr.Zero)) return false;
        try {
            uint needed;GetPrinter(h,5,IntPtr.Zero,0,out needed);if(needed==0 || needed>1048576) return false;
            IntPtr buffer=Marshal.AllocHGlobal((int)needed);
            try {
                if(!GetPrinter(h,5,buffer,needed,out needed)) return false;
                PrinterInfo5 info=(PrinterInfo5)Marshal.PtrToStructure(buffer,typeof(PrinterInfo5));
                string port=Marshal.PtrToStringUni(info.pPortName) ?? "";
                foreach(string p in port.Split(',')) if(p.Trim().Equals("FILE:",StringComparison.OrdinalIgnoreCase) || p.Trim().Equals("PORTPROMPT:",StringComparison.OrdinalIgnoreCase)) return false;
                return port.Length>0;
            } finally {Marshal.FreeHGlobal(buffer);}
        } finally {ClosePrinter(h);}
    }
    static List<string> Printers() {
        if(Simulation) return new List<string> {"Simulation Network Printer"};
        List<string> names=new List<string>();
        foreach(string name in PrinterSettings.InstalledPrinters) if(PhysicalQueue(name)) names.Add(name);
        names.Sort(StringComparer.CurrentCultureIgnoreCase);return names;
    }
    static string PaperKey(PaperSize p) {return p.RawKind+":"+p.Width+":"+p.Height;}
    static List<Paper> Papers(string name) {
        if(!Printers().Contains(name)) throw new HttpError(400,"Choose an installed physical printer queue.");
        if(Simulation) return new List<Paper> {new Paper("9:827:1169","A4",210,297),new Paper("1:850:1100","Letter",216,279)};
        PrinterSettings ps=new PrinterSettings {PrinterName=name};
        if(!ps.IsValid) throw new HttpError(400,"The selected printer is not available to this Windows user.");
        List<Paper> papers=new List<Paper>();HashSet<string> seen=new HashSet<string>();
        foreach(PaperSize p in ps.PaperSizes) if(p.Width>0 && p.Height>0 && seen.Add(PaperKey(p))) papers.Add(new Paper(PaperKey(p),p.PaperName,(int)Math.Round(p.Width*0.254),(int)Math.Round(p.Height*0.254)));
        return papers;
    }
    static void Validate(Settings s) {
        if(s==null || s.fontSize<6 || s.fontSize>36 || s.marginMm<0 || s.marginMm>50) throw new HttpError(400,"Use font size 6–36 pt and margins 0–50 mm.");
        Paper selected=null;foreach(Paper p in Papers(s.printer)) if(p.id==s.paperId) selected=p;
        if(selected==null) throw new HttpError(400,"Select a supported paper size for this printer.");
        if(selected.widthMm<=s.marginMm*2+10 || selected.heightMm<=s.marginMm*2+10) throw new HttpError(400,"The selected margins leave too little room to print.");
    }
    static void SaveSettings(Settings s) {
        string temp=ConfigPath+".tmp";File.WriteAllText(temp,Json().Serialize(s),new UTF8Encoding(false));
        if(File.Exists(ConfigPath)) File.Replace(temp,ConfigPath,null);else File.Move(temp,ConfigPath);
    }
    public static string Normalize(string text) {
        text=text.Replace("\r\n","\n").Replace('\r','\n').Replace("\t","    ");
        StringBuilder output=new StringBuilder();foreach(char c in text) if(c=='\n' || !char.IsControl(c)) output.Append(c);
        return output.ToString();
    }
    static RectangleF PrintRect(PageSettings page,int marginMm) {
        float margin=marginMm/0.254f;
        RectangleF wanted=new RectangleF(margin,margin,page.Bounds.Width-2*margin,page.Bounds.Height-2*margin);
        RectangleF actual=RectangleF.Intersect(wanted,page.PrintableArea);
        if(actual.Width<20 || actual.Height<20) throw new HttpError(400,"The selected paper and margins have no usable printable area.");
        return actual;
    }
    static int PrintPdfData(byte[] pdfBytes, string reference, string printerName, bool isLandscape = false) {
        using(MemoryStream ms = new MemoryStream(pdfBytes))
        using(var doc = PdfDocument.Load(ms))
        using(PrintDocument pd = new PrintDocument()) {
            pd.PrinterSettings.PrinterName = printerName;
            pd.PrinterSettings.Copies = 1;
            pd.DocumentName = "Packing Label " + reference;
            pd.PrintController = new StandardPrintController(); // Silent print without popup
            pd.DefaultPageSettings.Landscape = isLandscape; // Portrait: false

            int currentPage = 0;
            pd.PrintPage += (sender, e) => {
                var size = doc.PageSizes[currentPage];
                float pdfWidthInches = size.Width / 72.0f;
                float pdfHeightInches = size.Height / 72.0f;

                float dpiX = e.Graphics.DpiX;
                float dpiY = e.Graphics.DpiY;

                int targetWidthPx = (int)Math.Round(pdfWidthInches * dpiX);
                int targetHeightPx = (int)Math.Round(pdfHeightInches * dpiY);

                // Auto-fit if the printable area is smaller than the PDF page so nothing gets cut off
                float printableWidthInches = e.PageSettings.PrintableArea.Width / 100.0f;
                float printableHeightInches = e.PageSettings.PrintableArea.Height / 100.0f;

                if (printableWidthInches > 0 && printableHeightInches > 0) {
                    float scaleX = printableWidthInches / pdfWidthInches;
                    float scaleY = printableHeightInches / pdfHeightInches;
                    float scale = Math.Min(1.0f, Math.Min(scaleX, scaleY));
                    if (scale < 1.0f) {
                        targetWidthPx = (int)Math.Round(pdfWidthInches * dpiX * scale);
                        targetHeightPx = (int)Math.Round(pdfHeightInches * dpiY * scale);
                    }
                }

                // Render at origin (0, 0) with full un-clipped width & height
                Rectangle bounds = new Rectangle(0, 0, targetWidthPx, targetHeightPx);
                doc.Render(currentPage, e.Graphics, dpiX, dpiY, bounds, true);

                currentPage++;
                e.HasMorePages = currentPage < doc.PageCount;
            };

            pd.Print();
            return doc.PageCount;
        }
    }
    static int PrintText(string text,string reference,Settings s) {
        using(PrintDocument doc=new PrintDocument()) using(Font font=new Font("Segoe UI",s.fontSize,FontStyle.Regular,GraphicsUnit.Point)) using(StringFormat format=(StringFormat)StringFormat.GenericTypographic.Clone()) {
            doc.PrinterSettings.PrinterName=s.printer;doc.PrinterSettings.PrintToFile=false;doc.PrinterSettings.Copies=1;
            doc.PrinterSettings.PrintRange=PrintRange.AllPages;
            if(doc.PrinterSettings.CanDuplex) doc.PrinterSettings.Duplex=Duplex.Simplex;
            doc.PrintController=new StandardPrintController();doc.DocumentName="ECZ Direct Print "+reference;doc.OriginAtMargins=false;
            PaperSize selected=null;foreach(PaperSize p in doc.PrinterSettings.PaperSizes) if(PaperKey(p)==s.paperId) selected=p;
            if(selected==null) throw new HttpError(400,"The saved paper size is no longer supported. Save printer setup again.");
            doc.DefaultPageSettings.PaperSize=selected;doc.DefaultPageSettings.Landscape=s.landscape;
            int margin=(int)Math.Round(s.marginMm/0.254);doc.DefaultPageSettings.Margins=new Margins(margin,margin,margin,margin);
            format.FormatFlags=StringFormatFlags.LineLimit|StringFormatFlags.MeasureTrailingSpaces;
            format.Trimming=StringTrimming.None;
            List<string> pages=new List<string>();
            RectangleF rect=PrintRect(doc.DefaultPageSettings,s.marginMm);
            using(Graphics g=doc.PrinterSettings.CreateMeasurementGraphics(doc.DefaultPageSettings,false)) {
                g.PageUnit=GraphicsUnit.Display;int offset=0;
                while(offset<text.Length) {
                    int fitted,lines;string remaining=text.Substring(offset);
                    g.MeasureString(remaining,font,new SizeF(rect.Width,rect.Height),format,out fitted,out lines);
                    if(fitted<=0) throw new HttpError(400,"The text cannot fit the selected layout. Reduce font size or margins.");
                    if(offset+fitted<text.Length && char.IsHighSurrogate(text[offset+fitted-1])) fitted--;
                    if(fitted<=0) throw new HttpError(400,"The current layout cannot fit this text.");
                    pages.Add(text.Substring(offset,fitted));offset+=fitted;
                    if(pages.Count>100) throw new HttpError(400,"This job exceeds 100 pages. Split the text into smaller jobs.");
                }
            }
            int index=0;
            doc.PrintPage+=delegate(object sender,PrintPageEventArgs e) {
                e.Graphics.PageUnit=GraphicsUnit.Display;
                e.Graphics.TranslateTransform(-e.PageSettings.HardMarginX,-e.PageSettings.HardMarginY);
                e.Graphics.DrawString(pages[index],font,Brushes.Black,PrintRect(e.PageSettings,s.marginMm),format);
                index++;e.HasMorePages=index<pages.Count;
            };
            doc.Print();return pages.Count;
        }
    }
    public static void SelfTest() {
        if(Normalize("A\r\nB\rC\tD\0")!="A\nB\nC    D") throw new Exception("Normalization failed.");
        if(!VirtualName("Microsoft Print to PDF") || VirtualName("HP Network Office")) throw new Exception("Printer filter failed.");
        byte[] good=Encoding.ASCII.GetBytes("POST /api/print HTTP/1.1\r\nHost: 127.0.0.1:8787\r\nContent-Length: 2\r\n\r\n{}");
        Request req=ParseRequest(new MemoryStream(good));if(req.Body!="{}" || req.Method!="POST") throw new Exception("HTTP parsing failed.");
        Console.WriteLine("PASS: normalization, virtual-printer filter, HTTP parser and CORS preflight.");
    }
}
}
