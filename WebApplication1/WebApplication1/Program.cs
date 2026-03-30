using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddControllersWithViews();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
	options.AddPolicy("AngularFrontend", policy =>
	{
		policy.WithOrigins("http://localhost:4200")
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var hasRealMySqlConnection = !string.IsNullOrWhiteSpace(connectionString)
	&& !connectionString.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase);

if (hasRealMySqlConnection)
{
	builder.Services.AddDbContext<TaskManagerDbContext>(options => options.UseMySQL(connectionString!));
}
else
{
	builder.Services.AddDbContext<TaskManagerDbContext>(options => options.UseInMemoryDatabase("TaskManagerLocalDev"));
}
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<TaskManagerDbContext>();

	if (!hasRealMySqlConnection)
	{
		await db.Database.EnsureCreatedAsync();
	}

	var existingTasks = await db.Tasks.ToListAsync();
	var placeholderTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"Set up project board",
		"Implement task API",
		"Polish UI"
	};
	var shouldReplacePlaceholderSeed = existingTasks.Count > 0
		&& existingTasks.All(t => placeholderTitles.Contains(t.Title));

	if (!existingTasks.Any() || shouldReplacePlaceholderSeed)
	{
		if (shouldReplacePlaceholderSeed)
		{
			db.Tasks.RemoveRange(existingTasks);
		}

		db.Tasks.AddRange(
			new WebApplication1.Models.Task
			{
				Title = "Pay electricity and internet bills",
				Description = "Pay both bills before the due date to avoid late fees.",
				IsCompleted = true,
				CreatedAt = DateTime.UtcNow.AddDays(-6),
				UpdatedAt = DateTime.UtcNow.AddDays(-5)
			},
			new WebApplication1.Models.Task
			{
				Title = "Book dentist appointment",
				Description = "Call City Dental Clinic and schedule a cleaning for next week.",
				IsCompleted = false,
				CreatedAt = DateTime.UtcNow.AddDays(-4),
				UpdatedAt = DateTime.UtcNow.AddDays(-4)
			},
			new WebApplication1.Models.Task
			{
				Title = "Prepare monthly budget sheet",
				Description = "Update rent, groceries, transport, and savings categories.",
				IsCompleted = true,
				CreatedAt = DateTime.UtcNow.AddDays(-3),
				UpdatedAt = DateTime.UtcNow.AddDays(-2)
			},
			new WebApplication1.Models.Task
			{
				Title = "Buy groceries for the week",
				Description = "Milk, eggs, rice, vegetables, fruits, and cleaning supplies.",
				IsCompleted = false,
				CreatedAt = DateTime.UtcNow.AddDays(-2),
				UpdatedAt = DateTime.UtcNow.AddDays(-2)
			},
			new WebApplication1.Models.Task
			{
				Title = "Finish project status report",
				Description = "Summarize milestones, blockers, and next sprint priorities.",
				IsCompleted = false,
				CreatedAt = DateTime.UtcNow.AddDays(-1),
				UpdatedAt = DateTime.UtcNow.AddDays(-1)
			},
			new WebApplication1.Models.Task
			{
				Title = "Renew car insurance",
				Description = "Compare two providers and complete renewal online.",
				IsCompleted = false,
				CreatedAt = DateTime.UtcNow.AddDays(-1),
				UpdatedAt = DateTime.UtcNow.AddDays(-1)
			},
			new WebApplication1.Models.Task
			{
				Title = "30-minute evening walk",
				Description = "Walk at 7 PM and track steps in health app.",
				IsCompleted = true,
				CreatedAt = DateTime.UtcNow.AddHours(-30),
				UpdatedAt = DateTime.UtcNow.AddHours(-29)
			},
			new WebApplication1.Models.Task
			{
				Title = "Call parents",
				Description = "Weekend check-in call around 8 PM.",
				IsCompleted = false,
				CreatedAt = DateTime.UtcNow,
				UpdatedAt = DateTime.UtcNow
			}
		);

		await db.SaveChangesAsync();
	}
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}
app.UseCors("AngularFrontend");
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=TaskMvc}/{action=Index}/{id?}");

app.Run();
