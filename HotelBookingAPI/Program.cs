using HotelBookingAPI.Connection;
using HotelBookingAPI.Repository;
using Serilog;
using Serilog.Events; // Add this if you need to specify log levels

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// Initialize Serilog from appsettings.json
builder.Host.UseSerilog((context,services, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<SqlConnectionFactory>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<RoomTypeRepository>();
builder.Services.AddScoped<RoomRepository>();
builder.Services.AddScoped<RoomAmenityRepository>();
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<HotelSearchRepository>();
builder.Services.AddScoped<AmenityRepository>();
builder.Services.AddAuthentication("Windows");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()||app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
