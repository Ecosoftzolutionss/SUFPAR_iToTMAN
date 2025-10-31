using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO.Ports;





namespace IERP
{
    public partial class PORT : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string[] ports = SerialPort.GetPortNames();
            Label2.Text = "Available Ports: " + string.Join(", ", ports);
        }

        protected void Button1_Click(object sender, EventArgs e)
        {


          

            string portName = TextBox2.Text;  // Replace with your COM port name
            int baudRate = 9600;       // Baud rate
            string dataReceived = string.Empty;


            using (SerialPort serialPort = new SerialPort(portName, baudRate))
            {
                try
                {
                    serialPort.Open();
                    dataReceived = serialPort.ReadLine(); // Reading data from the port
                    TextBox1.Text= dataReceived;
                }
                catch (Exception ex)
                {
                    // Handle exception (e.g., port not available)
                    dataReceived = $"Error: {ex.Message}";

                    Label1.Text = $"Error: {ex.Message}"; 

                }
                finally
                {
                    serialPort.Close(); // Close port after reading
                }
            }

        }
    }
}