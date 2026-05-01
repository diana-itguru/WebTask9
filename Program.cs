using MongoDB.Driver;
using Microsoft.Extensions.DependencyInjection;
using Task9;

var builder = WebApplication.CreateBuilder(args);

// MongoDB
var mongoClient = new MongoClient("mongodb+srv://Diana:iuca12345@diana.cnmncgs.mongodb.net/?appName=Diana");
var database = mongoClient.GetDatabase("Diana");

// Регистрируем коллекцию пользователей
builder.Services.AddSingleton(database.GetCollection<User>("Users"));

var app = builder.Build();

// Middleware 
app.UseMiddleware<AuthMiddleware>();

// 1. Отправка OTP
app.MapPost("/auth/send-otp", async (string email, IMongoCollection<User> users) => {
    var otp = new Random().Next(100000, 999999).ToString();
    var expiry = DateTime.UtcNow.AddMinutes(5);

    var user = await users.Find(u => u.Email == email).FirstOrDefaultAsync();
    if (user == null) {
        user = new User { Email = email, OtpCode = otp, OtpExpiry = expiry };
        await users.InsertOneAsync(user);
    } else {
        var update = Builders<User>.Update.Set(u => u.OtpCode, otp).Set(u => u.OtpExpiry, expiry);
        await users.UpdateOneAsync(u => u.Email == email, update);
    }

    await EmailService.SendOtpAsync(email, otp);
    return Results.Ok("Код отправлен на почту");
});

// 2. Проверка OTP
app.MapPost("/auth/verify-otp", async (string email, string code, IMongoCollection<User> users) => {
    var user = await users.Find(u => u.Email == email).FirstOrDefaultAsync();

    if (user == null || user.OtpCode != code || user.OtpExpiry < DateTime.UtcNow)
        return Results.BadRequest("Неверный или просроченный код");

    // Активируем пользователя
    var update = Builders<User>.Update.Set(u => u.IsActive, true).Set(u => u.OtpCode, null);
    await users.UpdateOneAsync(u => u.Email == email, update);

    // Генерируем токен (используй свой TokenService)
    var token = TokenService.GenerateToken(user); 
    return Results.Ok(new { Token = token });
});
