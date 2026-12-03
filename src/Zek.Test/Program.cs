using BenchmarkDotNet.Running;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Zek.Office;
using Zek.Test;
using Zek.Utils;

Console.OutputEncoding = Encoding.UTF8;



var str = "Hello World! 1234567890 გიორგი !@#$%^&*()";
var encoded = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(str));
var decoded = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(encoded));

Console.WriteLine(str);
Console.WriteLine(encoded);
Console.WriteLine(decoded);



//for (int i = 0; i < 1000; i++)
//{
//    //var s = PasswordHelper.Generate(10, 10, 10, 0);
//    var s1 = RandomNumberGenerator.GetString(PasswordHelper.Uppercase + PasswordHelper.Lowercase + PasswordHelper.Digits, 32);
//    Console.WriteLine("S1: " + s1);

//    var s2 = RandomNumberGenerator.GetString(UrlShortener.Base62Chars, 32);
//    Console.WriteLine("S2: " + s2);

//    var bytes = RandomNumberGenerator.GetBytes(32);
//    var s3 = WebEncoders.Base64UrlEncode(bytes);
//    Console.WriteLine("S3: " + s3);

//    var s4 = Base64Url.EncodeToString(bytes);
//    Console.WriteLine("S4: " + s4);


//    Console.WriteLine();
//    Console.WriteLine();
//}

//BenchmarkRunner.Run<BenchmarkExecutor>();
Console.ReadKey();