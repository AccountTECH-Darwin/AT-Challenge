using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using net.Repositories;
using net.Services;

namespace net
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend",
                    builder =>
                    {
                        builder.WithOrigins("http://127.0.0.1:5173")
                            .AllowCredentials()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    });
            });

            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IAgentRepository, AgentRepository>();
            services.AddScoped<ISessionRepository, SessionRepository>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend");

            app.UseMvc();

            SeedAdminUser(app.ApplicationServices);
        }

        private void SeedAdminUser(IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var agentRepo = scope.ServiceProvider.GetRequiredService<IAgentRepository>();
                var hasher    = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

                try
                {
                    if (!agentRepo.AnyAgentExists())
                    {
                        agentRepo.CreateAgent(new net.DTOs.CreateAgentDto
                        {
                            FirstName    = "Admin",
                            LastName     = "User",
                            PhoneNumber  = "+10000000000",
                            Username     = "admin",
                            PasswordHash = hasher.Hash("Password123!"),
                            ParentId     = null
                        });
                    }
                }
                catch
                {
                    // DB may not be ready yet (migration not run); skip seeding silently.
                }
            }
        }
    }
}
