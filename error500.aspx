<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="error500.aspx.cs" Inherits="testing.Error500" %>
<!DOCTYPE html>
<html lang="ar" dir="rtl">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>الصفحة غير موجودة</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', sans-serif;
        }
        
        body {
            background: #f8f9fa;
            color: #333;
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 20px;
            line-height: 1.6;
        }
        
        .container {
            max-width: 500px;
            width: 100%;
            text-align: center;
            padding: 20px;
        }
        
        h1 {
            font-size: 1.8rem;
            color: #4361ee;
            margin-bottom: 20px;
            font-weight: 600;
        }
        
        .error-message {
            font-size: 1.1rem;
            color: #555;
            margin-bottom: 30px;
            line-height: 1.8;
        }
        
        .support {
            margin-top: 30px;
            color: #666;
            font-size: 1rem;
            padding-top: 20px;
            border-top: 1px solid #eee;
        }
        
        .login-link {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            text-decoration: none;
            padding: 12px 25px;
            background: linear-gradient(135deg, #4361ee 0%, #3a0ca3 100%);
            color: white;
            font-size: 1.1rem;
            border-radius: 8px;
            transition: all 0.3s ease;
            margin-top: 15px;
            font-weight: 600;
            box-shadow: 0 4px 10px rgba(67, 97, 238, 0.25);
        }

        .login-link:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 15px rgba(67, 97, 238, 0.4);
            background: linear-gradient(135deg, #3a0ca3 0%, #4361ee 100%);
        }
        
        .login-link i {
            margin-left: 8px;
        }
    </style>
</head>
<body>
    <div class="container">
        <h1>Sorry, page not found</h1>
        <p class="error-message">Sorry, the page you are looking for does not exist or has been moved.</p>
        <div class="support">
            <p>للمساعدة، يرجى التواصل مع الدعم الفني على الرقم: 2002</p> <br />
            <a class="login-link" href="dashboard.aspx">
                 العودة الى لوحة التحكم
            </a>
        </div>
    </div>
</body>
</html>