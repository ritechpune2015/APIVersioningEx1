using Asp.Versioning;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApiVersioning(
	 opt => {
		 opt.DefaultApiVersion = new ApiVersion(1,0);
		opt.AssumeDefaultVersionWhenUnspecified = true;
		 opt.ReportApiVersions = true;
		 //opt.ApiVersionReader = ApiVersionReader.Combine(
		 //  new UrlSegmentApiVersionReader(),
		 //  new QueryStringApiVersionReader(),
		 //  new HeaderApiVersionReader(),
		 //  new MediaTypeApiVersionReader()
		 // );

		 opt.ApiVersionReader = new UrlSegmentApiVersionReader();

		 opt.ApiVersionReader = new QueryStringApiVersionReader("api-version");
	 }
	).AddApiExplorer(opt => {
		opt.GroupNameFormat = "'v'V";
		opt.SubstituteApiVersionInUrl = true;
	});
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
