<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="HSMI_E2MS.Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
    <!-- Add in your <head> -->
<script src="https://cdn.jsdelivr.net/npm/@fingerprintjs/fingerprintjs@4/dist/fp.min.js"></script>
<head runat="server">
    <meta charset="utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <title>Login Form | iTOTMAN</title>
    <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>
    <script src="Referpak/src/js/sweetalert.js"></script>
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, sans-serif;
            overflow: hidden;
        }
        .slider {
            position: relative;
            height: 100vh;
            width: 100%;
            overflow: hidden;
        }
        .slide {
            position: absolute;
            height: 100%;
            width: 100%;
            background-size: cover;
            background-position: center;
            opacity: 0;
            transform: scale(1);
            transition: opacity 1s ease-in-out;
            animation: zoom 10s ease-in-out infinite;
            z-index: 0;
        }
        .slide.active {
            opacity: 1;
            z-index: 1;
        }
        @keyframes zoom {
            0% { transform: scale(1); }
            50% { transform: scale(1.08); }
            100% { transform: scale(1); }
        }
/*        .container {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 2;
        }*/
/*        .login-card {
            background: rgb(110 116 123 / 70%);
            border-radius: 20px;
            padding: 27px 30px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
            width: 358px;
            text-align: center;
            height: 398px;
            position: absolute;
            top: 19%;
            right: 2%;
        }*/
        .login-card img {
            width: 100px;
            margin-bottom: 20px;
        }
        .input-group {
            position: relative;
            margin: 17px 0;
        }
        .input-group input {
            width: 100%;
                padding: 14px 15px 12px 40px;
            border: none;
            border-radius: 8px;
            background-color: #fff;
            color: black;
            font-size: 14px;
            box-sizing: border-box; /* Ensure padding is included in width */
            font-weight: bold;
        }
        .input-group input::placeholder {
            color: #ccc;
        }
        .input-group .icon {
            position: absolute;
            top: 50%;
            left: 15px;
            transform: translateY(-50%);
            color: white;
        }
        .login-button {
            margin-top: 20px;
            padding: 13px;
            width: 100%; /* Match input width */
            border: none;
            border-radius: 8px; /* Match input border-radius */
            background: #006728;
            color: white;
            font-weight: bold;
            cursor: pointer;
            font-size: 15px;
            box-sizing: border-box; /* Ensure padding is included in width */
        }
        .login-button:hover {
            opacity: 0.9;
        }
        @keyframes blink {
            0% { opacity: 1; }
            50% { opacity: 0; }
            100% { opacity: 1; }
        }
        .blinking-text {
            animation: blink 1s infinite;
        }
        .logo-container {
            position: absolute;
            top: 0px;
            left: 0;
            width: 100vw;
            background: #00430E;
            min-height: 88px;
            display: flex;
            flex-direction: column;
            align-items: flex-start;
            z-index: 3;
            padding-top: 10px;
                padding-left: 20px;
                    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
        }
        .logo-container img {
            width: 150px;
            margin-top: 5px;
             margin-bottom: 5px;
        }
        .slogan-text {
            color: white;
            font-size: 24px;
            font-weight: bold;
            z-index: 2;
            text-shadow: 0 0 10px rgba(0, 0, 0, 0.5);
            margin: 0;
            padding: 0;
        }
        .blue-text {
            color: #00f;
        }
        .black-text{
            color:#000;
        }
body {
    /* 👈 NEW: fallback white bg; actual image (~/UploadedLogos/sufpar_background.png, if found)
       set inline (server-side) via bodyTag.Style in code-behind, independent of ATTR1 */
    background: #ffffff;
    background-size: cover;
    background-position: center;
    background-repeat: no-repeat;
    background-attachment: fixed;
    height: 100vh;
    width: 100vw;
    margin: 0;
}

/* ✅ White + Blue swirl background (recreated design, no static jpg needed) */
.bg-swirl {
    position: fixed;
    top: 0;
    left: 0;
    width: 100vw;
    height: 100vh;
    z-index: 0;
}

/* ✅ Top-left brand logo box (dynamic - bound from PLANT_MASTER.ATTR1) */
.brand-logo-box {
    position: absolute;
    top: 30px;
    z-index: 10;
    width: 460px;
    padding-left: 92px;
}
.brand-logo-box img {
    width: 80%;
    display: block;
}

.container {
    position: absolute;
    top: 20%;               /* Adjust as needed */
    right: 5%;              /* Align container to the left */
    width: auto;
    height: auto;
    z-index: 2;
}

.login-card {
/*   background: rgb(64 80 120 / 25%);
    opacity: 0.7;*/
background: rgb(190 190 190 / 14%);
    border-radius: 20px;
    padding: 27px 30px;
    box-shadow: 0 5px 15px rgba(0,0,0,0.2);
    width: 350px;
    text-align: center;
    height: 423px;
}

.field-label {
    display: block;
    text-align: left;
    font-size: 14px;
    font-weight: bold;
    color: #fff;
    margin-bottom: 5px;
    margin-left: 5px;
}
.input-group {
    position: relative;
    margin: 20px 0;
}
.animated-text {
    position: absolute;
    top: 211px;
    left: 121px;
    text-align: left;
    color: #006728;

    font-size: 70px;
    font-weight: bold;
    line-height: 1.4;
    z-index: 5;
        text-shadow: 6px -1px 2px rgba(128, 128, 128, 0.5);
}

.animated-text .line {
    opacity: 0;
    transform: translateY(50px);
    animation: slideUpOnce 1s ease-out forwards;
}

.animated-text .line:nth-child(1) {
    animation-delay: 0s;
}

.animated-text .line:nth-child(2) {
    animation-delay: 0.3s; /* konchem tvaraga start avvali ante delay tagginchadam */
}

.animated-text .line:nth-child(3) {
    animation-delay: 0.6s; /* konchem tvaraga start avvali ante delay tagginchadam */
}



@keyframes slideUpOnce {
    0% {
        opacity: 0;
        transform: translateY(50px);
    }
    100% {
        opacity: 1;
        transform: translateY(0);
    }
}




    </style>
</head>
<body runat="server" id="bodyTag">



    <!-- ✅ Top-left company logo (dynamic - from PLANT_MASTER.ATTR1) -->
    <div class="brand-logo-box">
        <asp:Image ID="imgCompanyLogo" runat="server" AlternateText="Company Logo" />
        <asp:Literal ID="litNoLogo" runat="server" Text="No Image" Visible="false"></asp:Literal>
    </div>

    <div class="container">
        <div class="login-card">
            <div class="avatar Classical">
                <img src="img/image 66.png" alt="Profile Icon"/>
            </div>
            <form id="form1" runat="server">
                <div class="input-group">
                      <label for="user" class="field-label">Username</label>
                    <i class="fa fa-user icon"></i>
                    <asp:TextBox runat="server" ID="user" placeholder="Enter Username" type="text" required="" autocomplete="off"></asp:TextBox>
                </div>
                <div class="input-group">
                         <label for="pass" class="field-label">Password</label>
                    <i class="fa fa-lock icon"></i>
                    <asp:TextBox runat="server" ID="pass" placeholder="Enter Password" type="password" required=""></asp:TextBox>
                </div>
                <div>
                    <asp:Label ID="Label1" runat="server" Text="Label" Visible="false" Font-Bold="true" ForeColor="Red" Style="font-size:25px;" CssClass="blinking-text"></asp:Label>
                </div>
                <div id="warning"></div>
                <asp:Button runat="server" ID="but" Text="Login" OnClick="but_Click" CssClass="login-button"/>
                <asp:HiddenField ID="hdnDeviceId" runat="server" />
            </form>
            <div style="display: flex
;
    justify-content: space-between;
       color: #999aa2;
    font-size: 12px;">
                <p>Build Date : 10-09-2025</p>
                <p>Version : 1.0.0</p>
            </div>
        </div>
    </div>
<div id="animatedText" class="animated-text">
    <div class="line">CREATE</div>
    <div class="line">TRIMS</div>
    <div class="line">SCIENCE</div>
</div>



    <script type="text/javascript">
        $(document).ready(function () {
            // Blinking text handler
            setTimeout(function () {
                $("#Label1").removeClass("blinking-text").hide();
            }, 5000);
            // Slider functionality
            let slides = $('.slide');
            let currentSlide = 0;
            function nextSlide() {
                slides.eq(currentSlide).removeClass('active');
                currentSlide = (currentSlide + 1) % slides.length;
                slides.eq(currentSlide).addClass('active');
            }
            // Start the slider
            setInterval(nextSlide, 5000); // Change slide every 5 seconds
        });
        async function getStableDeviceId() {

            // 1. Canvas Fingerprint (stable)
            function getCanvasFingerprint() {
                try {
                    const canvas = document.createElement('canvas');
                    const ctx = canvas.getContext('2d');
                    ctx.textBaseline = 'top';
                    ctx.font = '14px Arial';
                    ctx.fillStyle = '#f60';
                    ctx.fillRect(125, 1, 62, 20);
                    ctx.fillStyle = '#069';
                    ctx.fillText('Device fingerprint', 2, 15);
                    ctx.fillStyle = 'rgba(102,204,0,0.7)';
                    ctx.fillText('Device fingerprint', 4, 17);
                    return canvas.toDataURL();
                } catch (e) {
                    return 'canvas-error';
                }
            }

            // 2. WebGL (REMOVE instability → return constant)
            function getWebGLFingerprint() {
                return 'webgl-stable';
            }

            // 3. Stable Hardware Info (NO unstable values)
            function getHardwareInfo() {
                return [
                    navigator.userAgent,
                    navigator.platform,
                    navigator.language,
                    screen.width + 'x' + screen.height,
                    screen.colorDepth,
                    new Date().getTimezoneOffset()
                ].join('|');
            }

            // 4. Hash Function (with fallback)
            async function hashString(str) {

                // Fallback for HTTP / old browser
                if (!window.crypto || !window.crypto.subtle) {
                    console.warn("crypto.subtle not available, using fallback hash");

                    let hash = 0;
                    for (let i = 0; i < str.length; i++) {
                        hash = ((hash << 5) - hash) + str.charCodeAt(i);
                        hash |= 0;
                    }
                    return "fallback_" + Math.abs(hash);
                }

                const msgBuffer = new TextEncoder().encode(str);
                const hashBuffer = await crypto.subtle.digest('SHA-256', msgBuffer);
                const hashArray = Array.from(new Uint8Array(hashBuffer));

                return hashArray.map(b => b.toString(16).padStart(2, '0')).join('');
            }

            try {

                // 5. Combine all fingerprints
                const combined =
                    getCanvasFingerprint() +
                    getWebGLFingerprint() +
                    getHardwareInfo();

                const hardwareId = await hashString(combined);

                // 6. LOCAL STORAGE → MAIN LOGIC
                const storedId = localStorage.getItem('device_hw_id');

                if (storedId) {
                    // Always return same ID (WiFi change ayina same untundi)
                    return storedId;
                } else {
                    // First time → store
                    localStorage.setItem('device_hw_id', hardwareId);
                    return hardwareId;
                }

            } catch (err) {
                console.error("Device ID generation failed:", err);
                return "error_device_id";
            }
        }

        // 7. Set to hidden field
        getStableDeviceId().then(function (deviceId) {
            console.log("Stable Device ID:", deviceId);

            document.getElementById('<%= hdnDeviceId.ClientID %>').value = deviceId;
        });
    </script>
</body>
</html>
