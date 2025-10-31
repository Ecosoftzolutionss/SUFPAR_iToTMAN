<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PORT.aspx.cs" Inherits="IERP.PORT" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div> 
            ports  : <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox><br />
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox><br />
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" /><br />
            <asp:Label ID="Label1" runat="server" Text=""></asp:Label><br />
             <asp:Label ID="Label2" runat="server" Text=""></asp:Label><br />


             <asp:Button ID="Button2" runat="server" Text="Button" OnClientClick="readSerialPort()" /><br />

            <button onclick="listSerialPorts()">List Available Ports</button>
<select id="portList">
    <option value="">Select a Serial Port</option>
     <option value="COM1">COM1</option>
</select>
<button onclick="selectSerialPort()">Manually Select Port</button>
<button onclick="readSerialPort()">Read Serial Data</button>
        </div>
    </form>
    <script>
        let selectedPort = null;

        async function listSerialPorts() {
            try {
                const ports = await navigator.serial.getPorts(); // Get previously allowed ports
                const select = document.getElementById("portList");
                select.innerHTML = ""; // Clear previous options

                if (ports.length === 0) {
                    alert("No available serial ports. Please select one manually.");
                    return;
                }

                ports.forEach((port, index) => {
                    let option = document.createElement("option");
                    option.value = index;
                    option.textContent = `Serial Port ${index + 1}`;
                    select.appendChild(option);
                });

                alert("Ports listed successfully! Select a port from the dropdown.");
            } catch (error) {
                console.error("Error listing ports:", error);
                alert("Error: " + error.message);
            }
        }

        async function selectSerialPort() {
            try {
                selectedPort = await navigator.serial.requestPort(); // User manually selects a port
                console.log("Port Selected:", selectedPort);
                alert("Port Selected Successfully!");
            } catch (error) {
                console.error("Error selecting port:", error);
                alert("Error: " + error.message);
            }
        }

        async function readSerialPort() {
            try {
                if (!selectedPort) {
                    alert("No port selected! Please select a port first.");
                    return;
                }

                await selectedPort.open({ baudRate: 9600 }); // Open selected port

                const reader = selectedPort.readable.getReader();
                const decoder = new TextDecoder();

                while (true) {
                    const { value, done } = await reader.read();
                    if (done) break; // Exit loop if the reader is done

                    let data = decoder.decode(value);
                    console.log("Received:", data);
                    alert("Received Data: " + data);
                }

                reader.releaseLock();
                await selectedPort.close();
            } catch (error) {
                console.error("Serial Error:", error);
                alert("Error: " + error.message);
            }
        }
    </script>
</body>
</html>
