<div id="top">

<!-- HEADER STYLE: CLASSIC -->
<div align="center">

<img src="readmeai/assets/logos/purple.svg" width="30%" style="position: relative; top: 0; right: 0;" alt="Project Logo"/>

# <code>❯ REPLACE-ME</code>

<em></em>

<!-- BADGES -->
<!-- local repository, no metadata badges. -->

<em>Built with the tools and technologies:</em>

<img src="https://img.shields.io/badge/JSON-000000.svg?style=default&logo=JSON&logoColor=white" alt="JSON">
<img src="https://img.shields.io/badge/EditorConfig-FEFEFE.svg?style=default&logo=EditorConfig&logoColor=black" alt="EditorConfig">
<img src="https://img.shields.io/badge/Docker-2496ED.svg?style=default&logo=Docker&logoColor=white" alt="Docker">
<img src="https://img.shields.io/badge/NuGet-004880.svg?style=default&logo=NuGet&logoColor=white" alt="NuGet">
<img src="https://img.shields.io/badge/GitHub%20Actions-2088FF.svg?style=default&logo=GitHub-Actions&logoColor=white" alt="GitHub%20Actions">

</div>
<br>

---

## Table of Contents

- [Table of Contents](#table-of-contents)
- [Overview](#overview)
- [Features](#features)
- [Project Structure](#project-structure)
    - [Project Index](#project-index)
- [Getting Started](#getting-started)
    - [Prerequisites](#prerequisites)
    - [Installation](#installation)
    - [Usage](#usage)
    - [Testing](#testing)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)
- [Acknowledgments](#acknowledgments)

---

## Overview



---

## Features

<code>❯ REPLACE-ME</code>

---

## Project Structure

```sh
└── /
    ├── .github
    │   └── workflows
    ├── Attributes
    │   ├── EmailSettings.cs
    │   └── StrongPasswordAttribute.cs
    ├── Controllers
    │   ├── AdminDashboardController.cs
    │   ├── ArticleController.cs
    │   ├── AuthController.cs
    │   ├── CompanyController.cs
    │   ├── ContactController.cs
    │   ├── ConversationsController.cs
    │   ├── FeatureController.cs
    │   ├── HomeController.cs
    │   ├── LawController.cs
    │   ├── MessagesController.cs
    │   ├── PermissionsController.cs
    │   ├── PlanController.cs
    │   ├── RolesController.cs
    │   └── UsersController.cs
    ├── DTOs
    │   ├── ArticleDto.cs
    │   ├── CompanyDto.cs
    │   ├── ContactUsDto.cs
    │   ├── ConversatioDto.cs
    │   ├── CreateConversationDto.cs
    │   ├── CreateMessageDto.cs
    │   ├── CreateUserDto.cs
    │   ├── FeatureDto.cs
    │   ├── ForgetPasswordDto.cs
    │   ├── InputServiceProviderDto.cs
    │   ├── LawDto.cs
    │   ├── LogInDto.cs
    │   ├── LogoutDto.cs
    │   ├── MessageDto.cs
    │   ├── PermissionDto.cs
    │   ├── RegisterDTO.cs
    │   ├── RequestPlanDto.cs
    │   ├── ResetPasswordDto.cs
    │   ├── RoleDto.cs
    │   ├── RoleInputDto.cs
    │   ├── ServiceProviderDto.cs
    │   ├── UserCompanyDto.cs
    │   ├── UserDto.cs
    │   ├── UserPlanDto.cs
    │   ├── UserPlanFeatureDto.cs
    │   ├── UserServiceProviderDto.cs
    │   └── UserWithServiceProviderDto.cs
    ├── Dockerfile
    ├── Fermy-BackEnd.csproj
    ├── Fermy-BackEnd.csproj.user
    ├── Fermy-BackEnd.http
    ├── Fermy-BackEnd.sln
    ├── Helpers
    │   ├── GenerateIdentificationNumber.cs
    │   ├── GenerateToken.cs
    │   ├── PasswordHasher.cs
    │   └── VerificationEmail.cs
    ├── Middleware
    │   ├── PermissionAuthorizationExtensions.cs
    │   ├── PermissionAuthorizationMiddleware.cs
    │   └── PermissionAuthorizationOptions.cs
    ├── Migrations
    │   ├── 20251124155034_init.Designer.cs
    │   ├── 20251124155034_init.cs
    │   ├── 20251124192809_FixedWindowAlgorithm.Designer.cs
    │   ├── 20251124192809_FixedWindowAlgorithm.cs
    │   ├── 20251124221530_AdminDashboard.Designer.cs
    │   ├── 20251124221530_AdminDashboard.cs
    │   ├── 20251125160815_NotificationAndLogs.Designer.cs
    │   ├── 20251125160815_NotificationAndLogs.cs
    │   └── DbEntityModelSnapshot.cs
    ├── Models
    │   ├── AiApiResponse.cs
    │   └── Data
    ├── Program.cs
    ├── Properties
    │   └── launchSettings.json
    ├── README.md
    ├── Resources
    │   ├── Fermy_BackEnd.Controllers.ArticleController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.ArticleController.en.resx
    │   ├── Fermy_BackEnd.Controllers.AuthController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.AuthController.en.resx
    │   ├── Fermy_BackEnd.Controllers.CompanyController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.CompanyController.en.resx
    │   ├── Fermy_BackEnd.Controllers.ContactController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.ContactController.en.resx
    │   ├── Fermy_BackEnd.Controllers.ConversationController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.ConversationController.en.resx
    │   ├── Fermy_BackEnd.Controllers.LawController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.LawController.en.resx
    │   ├── Fermy_BackEnd.Controllers.MessagesController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.MessagesController.en.resx
    │   ├── Fermy_BackEnd.Controllers.PermissionsController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.PermissionsController.en.resx
    │   ├── Fermy_BackEnd.Controllers.PlanController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.PlanController.en.resx
    │   ├── Fermy_BackEnd.Controllers.RolesController.ar.resx
    │   ├── Fermy_BackEnd.Controllers.RolesController.en.resx
    │   ├── Fermy_BackEnd.Controllers.UsersController.ar.resx
    │   └── Fermy_BackEnd.Controllers.UsersController.en.resx
    ├── Services
    │   ├── ActivityLogger.cs
    │   ├── CleanupExpiredTokensService.cs
    │   └── NotificationService.cs
    ├── appsettings.Development.json
    ├── appsettings.json
    ├── bin
    │   ├── Debug
    │   └── Release
    ├── obj
    │   ├── Debug
    │   ├── Fermy-BackEnd.csproj.nuget.dgspec.json
    │   ├── Fermy-BackEnd.csproj.nuget.g.props
    │   ├── Fermy-BackEnd.csproj.nuget.g.targets
    │   ├── Release
    │   ├── Sanad.csproj.nuget.dgspec.json
    │   ├── Sanad.csproj.nuget.g.props
    │   ├── Sanad.csproj.nuget.g.targets
    │   ├── project.assets.json
    │   └── project.nuget.cache
    └── publish
        ├── BCrypt.Net-Next.dll
        ├── Fermy-BackEnd.deps.json
        ├── Fermy-BackEnd.dll
        ├── Fermy-BackEnd.exe
        ├── Fermy-BackEnd.pdb
        ├── Fermy-BackEnd.runtimeconfig.json
        ├── Fermy-BackEnd.staticwebassets.endpoints.json
        ├── Microsoft.AspNetCore.Authentication.JwtBearer.dll
        ├── Microsoft.EntityFrameworkCore.Abstractions.dll
        ├── Microsoft.EntityFrameworkCore.Relational.dll
        ├── Microsoft.EntityFrameworkCore.dll
        ├── Microsoft.Extensions.Caching.Memory.dll
        ├── Microsoft.Extensions.DependencyInjection.Abstractions.dll
        ├── Microsoft.Extensions.DependencyInjection.dll
        ├── Microsoft.Extensions.Logging.Abstractions.dll
        ├── Microsoft.Extensions.Logging.dll
        ├── Microsoft.Extensions.Options.dll
        ├── Microsoft.IdentityModel.Abstractions.dll
        ├── Microsoft.IdentityModel.JsonWebTokens.dll
        ├── Microsoft.IdentityModel.Logging.dll
        ├── Microsoft.IdentityModel.Protocols.OpenIdConnect.dll
        ├── Microsoft.IdentityModel.Protocols.dll
        ├── Microsoft.IdentityModel.Tokens.dll
        ├── Microsoft.OpenApi.dll
        ├── Newtonsoft.Json.dll
        ├── Npgsql.EntityFrameworkCore.PostgreSQL.dll
        ├── Npgsql.dll
        ├── SendGrid.dll
        ├── StarkbankEcdsa.dll
        ├── Swashbuckle.AspNetCore.Swagger.dll
        ├── Swashbuckle.AspNetCore.SwaggerGen.dll
        ├── Swashbuckle.AspNetCore.SwaggerUI.dll
        ├── System.IdentityModel.Tokens.Jwt.dll
        ├── appsettings.Development.json
        ├── appsettings.json
        └── web.config
```

### Project Index

<details open>
	<summary><b><code>/</code></b></summary>
	<!-- __root__ Submodule -->
	<details>
		<summary><b>__root__</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ __root__</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Dockerfile'>Dockerfile</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/appsettings.Development.json'>appsettings.Development.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Fermy-BackEnd.sln'>Fermy-BackEnd.sln</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Fermy-BackEnd.csproj'>Fermy-BackEnd.csproj</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Fermy-BackEnd.csproj.user'>Fermy-BackEnd.csproj.user</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Fermy-BackEnd.http'>Fermy-BackEnd.http</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Program.cs'>Program.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/appsettings.json'>appsettings.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- Properties Submodule -->
	<details>
		<summary><b>Properties</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Properties</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Properties/launchSettings.json'>launchSettings.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- obj Submodule -->
	<details>
		<summary><b>obj</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ obj</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/Sanad.csproj.nuget.g.props'>Sanad.csproj.nuget.g.props</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/project.assets.json'>project.assets.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/Fermy-BackEnd.csproj.nuget.dgspec.json'>Fermy-BackEnd.csproj.nuget.dgspec.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/Fermy-BackEnd.csproj.nuget.g.props'>Fermy-BackEnd.csproj.nuget.g.props</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/Sanad.csproj.nuget.g.targets'>Sanad.csproj.nuget.g.targets</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/Fermy-BackEnd.csproj.nuget.g.targets'>Fermy-BackEnd.csproj.nuget.g.targets</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/obj/Sanad.csproj.nuget.dgspec.json'>Sanad.csproj.nuget.dgspec.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
			<!-- Debug Submodule -->
			<details>
				<summary><b>Debug</b></summary>
				<blockquote>
					<div class='directory-path' style='padding: 8px 0; color: #666;'>
						<code><b>⦿ obj.Debug</b></code>
					<!-- net8.0 Submodule -->
					<details>
						<summary><b>net8.0</b></summary>
						<blockquote>
							<div class='directory-path' style='padding: 8px 0; color: #666;'>
								<code><b>⦿ obj.Debug.net8.0</b></code>
							<table style='width: 100%; border-collapse: collapse;'>
							<thead>
								<tr style='background-color: #f8f9fa;'>
									<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
									<th style='text-align: left; padding: 8px;'>Summary</th>
								</tr>
							</thead>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/ApiEndpoints.json'>ApiEndpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.MessagesController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.MessagesController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.csproj.BuildWithSkipAnalyzers'>Fermy-BackEnd.csproj.BuildWithSkipAnalyzers</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.csproj.FileListAbsolute.txt'>Fermy-BackEnd.csproj.FileListAbsolute.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-Ba.52631C55.Up2Date'>Fermy-Ba.52631C55.Up2Date</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.MessagesController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.MessagesController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.UsersController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.UsersController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.AssemblyInfo.cs'>Fermy-BackEnd.AssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.AuthController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.AuthController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.GeneratedMSBuildEditorConfig.editorconfig'>Sanad.GeneratedMSBuildEditorConfig.editorconfig</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/staticwebassets.build.json'>staticwebassets.build.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/.NETCoreApp,Version=v8.0.AssemblyAttributes.cs'>.NETCoreApp,Version=v8.0.AssemblyAttributes.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.AuthController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.AuthController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.GeneratedMSBuildEditorConfig.editorconfig'>Fermy-BackEnd.GeneratedMSBuildEditorConfig.editorconfig</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.CompanyController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.CompanyController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.sourcelink.json'>Sanad.sourcelink.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/rjsmcshtml.dswa.cache.json'>rjsmcshtml.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ConversationController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ConversationController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PermissionsController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PermissionsController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.MvcApplicationPartsAssemblyInfo.cs'>Sanad.MvcApplicationPartsAssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.csproj.Up2Date'>Sanad.csproj.Up2Date</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.AssemblyInfo.cs'>Sanad.AssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/staticwebassets.references.upToDateCheck.txt'>staticwebassets.references.upToDateCheck.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.sourcelink.json'>Fermy-BackEnd.sourcelink.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PlanController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PlanController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.GlobalUsings.g.cs'>Sanad.GlobalUsings.g.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/rpswa.dswa.cache.json'>rpswa.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.MvcApplicationPartsAssemblyInfo.cs'>Fermy-BackEnd.MvcApplicationPartsAssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/rjsmrazor.dswa.cache.json'>rjsmrazor.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.pdb'>Fermy-BackEnd.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.RolesController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.RolesController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ContactController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ContactController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/rbcswa.dswa.cache.json'>rbcswa.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.csproj.BuildWithSkipAnalyzers'>Sanad.csproj.BuildWithSkipAnalyzers</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.LawController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.LawController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/staticwebassets.removed.txt'>staticwebassets.removed.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/staticwebassets.build.endpoints.json'>staticwebassets.build.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PermissionsController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PermissionsController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.csproj.FileListAbsolute.txt'>Sanad.csproj.FileListAbsolute.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.LawController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.LawController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy-BackEnd.GlobalUsings.g.cs'>Fermy-BackEnd.GlobalUsings.g.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ArticleController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ArticleController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ContactController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ContactController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.RolesController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.RolesController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.UsersController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.UsersController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Sanad.pdb'>Sanad.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PlanController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.PlanController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.CompanyController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.CompanyController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ConversationController.en.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ConversationController.en.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ArticleController.ar.resources'>Fermy_BackEnd.Resources.Fermy_BackEnd.Controllers.ArticleController.ar.resources</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
							</table>
							<!-- EndpointInfo Submodule -->
							<details>
								<summary><b>EndpointInfo</b></summary>
								<blockquote>
									<div class='directory-path' style='padding: 8px 0; color: #666;'>
										<code><b>⦿ obj.Debug.net8.0.EndpointInfo</b></code>
									<table style='width: 100%; border-collapse: collapse;'>
									<thead>
										<tr style='background-color: #f8f9fa;'>
											<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
											<th style='text-align: left; padding: 8px;'>Summary</th>
										</tr>
									</thead>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/EndpointInfo/Sanad.json'>Sanad.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/EndpointInfo/Fermy-BackEnd.json'>Fermy-BackEnd.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
									</table>
								</blockquote>
							</details>
							<!-- en Submodule -->
							<details>
								<summary><b>en</b></summary>
								<blockquote>
									<div class='directory-path' style='padding: 8px 0; color: #666;'>
										<code><b>⦿ obj.Debug.net8.0.en</b></code>
									<table style='width: 100%; border-collapse: collapse;'>
									<thead>
										<tr style='background-color: #f8f9fa;'>
											<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
											<th style='text-align: left; padding: 8px;'>Summary</th>
										</tr>
									</thead>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/en/Fermy-BackEnd.resources.cs'>Fermy-BackEnd.resources.cs</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
									</table>
								</blockquote>
							</details>
							<!-- ar Submodule -->
							<details>
								<summary><b>ar</b></summary>
								<blockquote>
									<div class='directory-path' style='padding: 8px 0; color: #666;'>
										<code><b>⦿ obj.Debug.net8.0.ar</b></code>
									<table style='width: 100%; border-collapse: collapse;'>
									<thead>
										<tr style='background-color: #f8f9fa;'>
											<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
											<th style='text-align: left; padding: 8px;'>Summary</th>
										</tr>
									</thead>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/obj/Debug/net8.0/ar/Fermy-BackEnd.resources.cs'>Fermy-BackEnd.resources.cs</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
									</table>
								</blockquote>
							</details>
						</blockquote>
					</details>
				</blockquote>
			</details>
			<!-- Release Submodule -->
			<details>
				<summary><b>Release</b></summary>
				<blockquote>
					<div class='directory-path' style='padding: 8px 0; color: #666;'>
						<code><b>⦿ obj.Release</b></code>
					<!-- net8.0 Submodule -->
					<details>
						<summary><b>net8.0</b></summary>
						<blockquote>
							<div class='directory-path' style='padding: 8px 0; color: #666;'>
								<code><b>⦿ obj.Release.net8.0</b></code>
							<table style='width: 100%; border-collapse: collapse;'>
							<thead>
								<tr style='background-color: #f8f9fa;'>
									<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
									<th style='text-align: left; padding: 8px;'>Summary</th>
								</tr>
							</thead>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/PublishOutputs.8c5392182a.txt'>PublishOutputs.8c5392182a.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.csproj.FileListAbsolute.txt'>Fermy-BackEnd.csproj.FileListAbsolute.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-Ba.52631C55.Up2Date'>Fermy-Ba.52631C55.Up2Date</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/PublishOutputs.c333f2c425.txt'>PublishOutputs.c333f2c425.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.AssemblyInfo.cs'>Fermy-BackEnd.AssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.GeneratedMSBuildEditorConfig.editorconfig'>Sanad.GeneratedMSBuildEditorConfig.editorconfig</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/staticwebassets.build.json'>staticwebassets.build.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/PublishOutputs.38f2393a5a.txt'>PublishOutputs.38f2393a5a.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/.NETCoreApp,Version=v8.0.AssemblyAttributes.cs'>.NETCoreApp,Version=v8.0.AssemblyAttributes.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/staticwebassets.publish.json'>staticwebassets.publish.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.GeneratedMSBuildEditorConfig.editorconfig'>Fermy-BackEnd.GeneratedMSBuildEditorConfig.editorconfig</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.sourcelink.json'>Sanad.sourcelink.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.deps.json'>Fermy-BackEnd.deps.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/rjsmcshtml.dswa.cache.json'>rjsmcshtml.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.MvcApplicationPartsAssemblyInfo.cs'>Sanad.MvcApplicationPartsAssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/staticwebassets.publish.endpoints.json'>staticwebassets.publish.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.csproj.Up2Date'>Sanad.csproj.Up2Date</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.AssemblyInfo.cs'>Sanad.AssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.deps.json'>Sanad.deps.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/PublishOutputs.d059aaf323.txt'>PublishOutputs.d059aaf323.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.sourcelink.json'>Fermy-BackEnd.sourcelink.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.GlobalUsings.g.cs'>Sanad.GlobalUsings.g.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/rpswa.dswa.cache.json'>rpswa.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.MvcApplicationPartsAssemblyInfo.cs'>Fermy-BackEnd.MvcApplicationPartsAssemblyInfo.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/rjsmrazor.dswa.cache.json'>rjsmrazor.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.pdb'>Fermy-BackEnd.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/rbcswa.dswa.cache.json'>rbcswa.dswa.cache.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/staticwebassets.build.endpoints.json'>staticwebassets.build.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/PublishOutputs.3c8829226e.txt'>PublishOutputs.3c8829226e.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.csproj.FileListAbsolute.txt'>Sanad.csproj.FileListAbsolute.txt</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Fermy-BackEnd.GlobalUsings.g.cs'>Fermy-BackEnd.GlobalUsings.g.cs</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/obj/Release/net8.0/Sanad.pdb'>Sanad.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
							</table>
						</blockquote>
					</details>
				</blockquote>
			</details>
		</blockquote>
	</details>
	<!-- Services Submodule -->
	<details>
		<summary><b>Services</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Services</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Services/CleanupExpiredTokensService.cs'>CleanupExpiredTokensService.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Services/ActivityLogger.cs'>ActivityLogger.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Services/NotificationService.cs'>NotificationService.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- Middleware Submodule -->
	<details>
		<summary><b>Middleware</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Middleware</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Middleware/PermissionAuthorizationOptions.cs'>PermissionAuthorizationOptions.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Middleware/PermissionAuthorizationMiddleware.cs'>PermissionAuthorizationMiddleware.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Middleware/PermissionAuthorizationExtensions.cs'>PermissionAuthorizationExtensions.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- Helpers Submodule -->
	<details>
		<summary><b>Helpers</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Helpers</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Helpers/VerificationEmail.cs'>VerificationEmail.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Helpers/PasswordHasher.cs'>PasswordHasher.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Helpers/GenerateToken.cs'>GenerateToken.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Helpers/GenerateIdentificationNumber.cs'>GenerateIdentificationNumber.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- .github Submodule -->
	<details>
		<summary><b>.github</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ .github</b></code>
			<!-- workflows Submodule -->
			<details>
				<summary><b>workflows</b></summary>
				<blockquote>
					<div class='directory-path' style='padding: 8px 0; color: #666;'>
						<code><b>⦿ .github.workflows</b></code>
					<table style='width: 100%; border-collapse: collapse;'>
					<thead>
						<tr style='background-color: #f8f9fa;'>
							<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
							<th style='text-align: left; padding: 8px;'>Summary</th>
						</tr>
					</thead>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/.github/workflows/readme.yml'>readme.yml</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
					</table>
				</blockquote>
			</details>
		</blockquote>
	</details>
	<!-- Attributes Submodule -->
	<details>
		<summary><b>Attributes</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Attributes</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Attributes/EmailSettings.cs'>EmailSettings.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Attributes/StrongPasswordAttribute.cs'>StrongPasswordAttribute.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- Models Submodule -->
	<details>
		<summary><b>Models</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Models</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Models/AiApiResponse.cs'>AiApiResponse.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
			<!-- Data Submodule -->
			<details>
				<summary><b>Data</b></summary>
				<blockquote>
					<div class='directory-path' style='padding: 8px 0; color: #666;'>
						<code><b>⦿ Models.Data</b></code>
					<table style='width: 100%; border-collapse: collapse;'>
					<thead>
						<tr style='background-color: #f8f9fa;'>
							<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
							<th style='text-align: left; padding: 8px;'>Summary</th>
						</tr>
					</thead>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Feature.cs'>Feature.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/User.cs'>User.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/PlanFeatur.cs'>PlanFeatur.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/UsageLogs.cs'>UsageLogs.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/DbEntity.cs'>DbEntity.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/ActivityLog.cs'>ActivityLog.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Plan.cs'>Plan.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Role.cs'>Role.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Notification.cs'>Notification.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/RequestPlan.cs'>RequestPlan.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Token.cs'>Token.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Permission.cs'>Permission.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Article.cs'>Article.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/ServiceProvider.cs'>ServiceProvider.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Law.cs'>Law.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Company.cs'>Company.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/DashbordUsers.cs'>DashbordUsers.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Conversation.cs'>Conversation.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/DashboardPermission.cs'>DashboardPermission.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/Message.cs'>Message.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
						<tr style='border-bottom: 1px solid #eee;'>
							<td style='padding: 8px;'><b><a href='/Models/Data/DashbordRole.cs'>DashbordRole.cs</a></b></td>
							<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
						</tr>
					</table>
				</blockquote>
			</details>
		</blockquote>
	</details>
	<!-- Controllers Submodule -->
	<details>
		<summary><b>Controllers</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Controllers</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/LawController.cs'>LawController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/ContactController.cs'>ContactController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/PermissionsController.cs'>PermissionsController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/HomeController.cs'>HomeController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/FeatureController.cs'>FeatureController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/AuthController.cs'>AuthController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/RolesController.cs'>RolesController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/MessagesController.cs'>MessagesController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/ConversationsController.cs'>ConversationsController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/ArticleController.cs'>ArticleController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/UsersController.cs'>UsersController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/AdminDashboardController.cs'>AdminDashboardController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/CompanyController.cs'>CompanyController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Controllers/PlanController.cs'>PlanController.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- publish Submodule -->
	<details>
		<summary><b>publish</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ publish</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/appsettings.Development.json'>appsettings.Development.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/Fermy-BackEnd.runtimeconfig.json'>Fermy-BackEnd.runtimeconfig.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/Fermy-BackEnd.deps.json'>Fermy-BackEnd.deps.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/web.config'>web.config</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/Fermy-BackEnd.pdb'>Fermy-BackEnd.pdb</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/Fermy-BackEnd.staticwebassets.endpoints.json'>Fermy-BackEnd.staticwebassets.endpoints.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/publish/appsettings.json'>appsettings.json</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- Migrations Submodule -->
	<details>
		<summary><b>Migrations</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Migrations</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/DbEntityModelSnapshot.cs'>DbEntityModelSnapshot.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251124221530_AdminDashboard.cs'>20251124221530_AdminDashboard.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251124192809_FixedWindowAlgorithm.cs'>20251124192809_FixedWindowAlgorithm.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251125160815_NotificationAndLogs.cs'>20251125160815_NotificationAndLogs.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251124155034_init.Designer.cs'>20251124155034_init.Designer.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251124192809_FixedWindowAlgorithm.Designer.cs'>20251124192809_FixedWindowAlgorithm.Designer.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251124155034_init.cs'>20251124155034_init.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251125160815_NotificationAndLogs.Designer.cs'>20251125160815_NotificationAndLogs.Designer.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Migrations/20251124221530_AdminDashboard.Designer.cs'>20251124221530_AdminDashboard.Designer.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- bin Submodule -->
	<details>
		<summary><b>bin</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ bin</b></code>
			<!-- Debug Submodule -->
			<details>
				<summary><b>Debug</b></summary>
				<blockquote>
					<div class='directory-path' style='padding: 8px 0; color: #666;'>
						<code><b>⦿ bin.Debug</b></code>
					<!-- net8.0 Submodule -->
					<details>
						<summary><b>net8.0</b></summary>
						<blockquote>
							<div class='directory-path' style='padding: 8px 0; color: #666;'>
								<code><b>⦿ bin.Debug.net8.0</b></code>
							<table style='width: 100%; border-collapse: collapse;'>
							<thead>
								<tr style='background-color: #f8f9fa;'>
									<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
									<th style='text-align: left; padding: 8px;'>Summary</th>
								</tr>
							</thead>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/appsettings.Development.json'>appsettings.Development.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Fermy-BackEnd.runtimeconfig.json'>Fermy-BackEnd.runtimeconfig.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Fermy-BackEnd.deps.json'>Fermy-BackEnd.deps.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Sanad.runtimeconfig.json'>Sanad.runtimeconfig.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Sanad.deps.json'>Sanad.deps.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Sanad.staticwebassets.endpoints.json'>Sanad.staticwebassets.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Fermy-BackEnd.pdb'>Fermy-BackEnd.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Sanad.pdb'>Sanad.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/Fermy-BackEnd.staticwebassets.endpoints.json'>Fermy-BackEnd.staticwebassets.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/appsettings.json'>appsettings.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
							</table>
							<!-- publish Submodule -->
							<details>
								<summary><b>publish</b></summary>
								<blockquote>
									<div class='directory-path' style='padding: 8px 0; color: #666;'>
										<code><b>⦿ bin.Debug.net8.0.publish</b></code>
									<table style='width: 100%; border-collapse: collapse;'>
									<thead>
										<tr style='background-color: #f8f9fa;'>
											<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
											<th style='text-align: left; padding: 8px;'>Summary</th>
										</tr>
									</thead>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/publish/appsettings.Development.json'>appsettings.Development.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/publish/Fermy-BackEnd.runtimeconfig.json'>Fermy-BackEnd.runtimeconfig.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/publish/Fermy-BackEnd.deps.json'>Fermy-BackEnd.deps.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/publish/web.config'>web.config</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/publish/Fermy-BackEnd.staticwebassets.endpoints.json'>Fermy-BackEnd.staticwebassets.endpoints.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Debug/net8.0/publish/appsettings.json'>appsettings.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
									</table>
								</blockquote>
							</details>
						</blockquote>
					</details>
				</blockquote>
			</details>
			<!-- Release Submodule -->
			<details>
				<summary><b>Release</b></summary>
				<blockquote>
					<div class='directory-path' style='padding: 8px 0; color: #666;'>
						<code><b>⦿ bin.Release</b></code>
					<!-- net8.0 Submodule -->
					<details>
						<summary><b>net8.0</b></summary>
						<blockquote>
							<div class='directory-path' style='padding: 8px 0; color: #666;'>
								<code><b>⦿ bin.Release.net8.0</b></code>
							<table style='width: 100%; border-collapse: collapse;'>
							<thead>
								<tr style='background-color: #f8f9fa;'>
									<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
									<th style='text-align: left; padding: 8px;'>Summary</th>
								</tr>
							</thead>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/appsettings.Development.json'>appsettings.Development.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Fermy-BackEnd.runtimeconfig.json'>Fermy-BackEnd.runtimeconfig.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Fermy-BackEnd.deps.json'>Fermy-BackEnd.deps.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Sanad.runtimeconfig.json'>Sanad.runtimeconfig.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Sanad.deps.json'>Sanad.deps.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Sanad.staticwebassets.endpoints.json'>Sanad.staticwebassets.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Fermy-BackEnd.pdb'>Fermy-BackEnd.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Sanad.pdb'>Sanad.pdb</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/Fermy-BackEnd.staticwebassets.endpoints.json'>Fermy-BackEnd.staticwebassets.endpoints.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
								<tr style='border-bottom: 1px solid #eee;'>
									<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/appsettings.json'>appsettings.json</a></b></td>
									<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
								</tr>
							</table>
							<!-- publish Submodule -->
							<details>
								<summary><b>publish</b></summary>
								<blockquote>
									<div class='directory-path' style='padding: 8px 0; color: #666;'>
										<code><b>⦿ bin.Release.net8.0.publish</b></code>
									<table style='width: 100%; border-collapse: collapse;'>
									<thead>
										<tr style='background-color: #f8f9fa;'>
											<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
											<th style='text-align: left; padding: 8px;'>Summary</th>
										</tr>
									</thead>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/appsettings.Development.json'>appsettings.Development.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/Sanad.runtimeconfig.json'>Sanad.runtimeconfig.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/Sanad.deps.json'>Sanad.deps.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/web.config'>web.config</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/Sanad.staticwebassets.endpoints.json'>Sanad.staticwebassets.endpoints.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/Sanad.pdb'>Sanad.pdb</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
										<tr style='border-bottom: 1px solid #eee;'>
											<td style='padding: 8px;'><b><a href='/bin/Release/net8.0/publish/appsettings.json'>appsettings.json</a></b></td>
											<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
										</tr>
									</table>
								</blockquote>
							</details>
						</blockquote>
					</details>
				</blockquote>
			</details>
		</blockquote>
	</details>
	<!-- Resources Submodule -->
	<details>
		<summary><b>Resources</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ Resources</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.LawController.ar.resx'>Fermy_BackEnd.Controllers.LawController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.MessagesController.ar.resx'>Fermy_BackEnd.Controllers.MessagesController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.PlanController.en.resx'>Fermy_BackEnd.Controllers.PlanController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.RolesController.en.resx'>Fermy_BackEnd.Controllers.RolesController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.ConversationController.ar.resx'>Fermy_BackEnd.Controllers.ConversationController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.RolesController.ar.resx'>Fermy_BackEnd.Controllers.RolesController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.AuthController.en.resx'>Fermy_BackEnd.Controllers.AuthController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.CompanyController.en.resx'>Fermy_BackEnd.Controllers.CompanyController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.PlanController.ar.resx'>Fermy_BackEnd.Controllers.PlanController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.MessagesController.en.resx'>Fermy_BackEnd.Controllers.MessagesController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.PermissionsController.ar.resx'>Fermy_BackEnd.Controllers.PermissionsController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.ArticleController.ar.resx'>Fermy_BackEnd.Controllers.ArticleController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.UsersController.ar.resx'>Fermy_BackEnd.Controllers.UsersController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.UsersController.en.resx'>Fermy_BackEnd.Controllers.UsersController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.ConversationController.en.resx'>Fermy_BackEnd.Controllers.ConversationController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.CompanyController.ar.resx'>Fermy_BackEnd.Controllers.CompanyController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.ContactController.en.resx'>Fermy_BackEnd.Controllers.ContactController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.ContactController.ar.resx'>Fermy_BackEnd.Controllers.ContactController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.ArticleController.en.resx'>Fermy_BackEnd.Controllers.ArticleController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.PermissionsController.en.resx'>Fermy_BackEnd.Controllers.PermissionsController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.AuthController.ar.resx'>Fermy_BackEnd.Controllers.AuthController.ar.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/Resources/Fermy_BackEnd.Controllers.LawController.en.resx'>Fermy_BackEnd.Controllers.LawController.en.resx</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
	<!-- DTOs Submodule -->
	<details>
		<summary><b>DTOs</b></summary>
		<blockquote>
			<div class='directory-path' style='padding: 8px 0; color: #666;'>
				<code><b>⦿ DTOs</b></code>
			<table style='width: 100%; border-collapse: collapse;'>
			<thead>
				<tr style='background-color: #f8f9fa;'>
					<th style='width: 30%; text-align: left; padding: 8px;'>File Name</th>
					<th style='text-align: left; padding: 8px;'>Summary</th>
				</tr>
			</thead>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/InputServiceProviderDto.cs'>InputServiceProviderDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/RoleInputDto.cs'>RoleInputDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/ContactUsDto.cs'>ContactUsDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/UserCompanyDto.cs'>UserCompanyDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/CreateMessageDto.cs'>CreateMessageDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/MessageDto.cs'>MessageDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/ServiceProviderDto.cs'>ServiceProviderDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/UserPlanFeatureDto.cs'>UserPlanFeatureDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/CreateUserDto.cs'>CreateUserDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/LogInDto.cs'>LogInDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/RegisterDTO.cs'>RegisterDTO.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/UserWithServiceProviderDto.cs'>UserWithServiceProviderDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/ConversatioDto.cs'>ConversatioDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/UserServiceProviderDto.cs'>UserServiceProviderDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/LawDto.cs'>LawDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/ForgetPasswordDto.cs'>ForgetPasswordDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/UserDto.cs'>UserDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/ArticleDto.cs'>ArticleDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/RequestPlanDto.cs'>RequestPlanDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/ResetPasswordDto.cs'>ResetPasswordDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/FeatureDto.cs'>FeatureDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/LogoutDto.cs'>LogoutDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/CompanyDto.cs'>CompanyDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/CreateConversationDto.cs'>CreateConversationDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/PermissionDto.cs'>PermissionDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/RoleDto.cs'>RoleDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
				<tr style='border-bottom: 1px solid #eee;'>
					<td style='padding: 8px;'><b><a href='/DTOs/UserPlanDto.cs'>UserPlanDto.cs</a></b></td>
					<td style='padding: 8px;'>Code>❯ REPLACE-ME</code></td>
				</tr>
			</table>
		</blockquote>
	</details>
</details>

---

## Getting Started

### Prerequisites

This project requires the following dependencies:

- **Programming Language:** CSharp
- **Package Manager:** Nuget
- **Container Runtime:** Docker

### Installation

Build  from the source and intsall dependencies:

1. **Clone the repository:**

    ```sh
    ❯ git clone ../
    ```

2. **Navigate to the project directory:**

    ```sh
    ❯ cd 
    ```

3. **Install the dependencies:**

<!-- SHIELDS BADGE CURRENTLY DISABLED -->
	<!-- [![docker][docker-shield]][docker-link] -->
	<!-- REFERENCE LINKS -->
	<!-- [docker-shield]: https://img.shields.io/badge/Docker-2CA5E0.svg?style={badge_style}&logo=docker&logoColor=white -->
	<!-- [docker-link]: https://www.docker.com/ -->

	**Using [docker](https://www.docker.com/):**

	```sh
	❯ docker build -t / .
	```
<!-- SHIELDS BADGE CURRENTLY DISABLED -->
	<!-- [![nuget][nuget-shield]][nuget-link] -->
	<!-- REFERENCE LINKS -->
	<!-- [nuget-shield]: https://img.shields.io/badge/C%23-239120.svg?style={badge_style}&logo=c-sharp&logoColor=white -->
	<!-- [nuget-link]: https://docs.microsoft.com/en-us/dotnet/csharp/ -->

	**Using [nuget](https://docs.microsoft.com/en-us/dotnet/csharp/):**

	```sh
	❯ dotnet restore
	```

### Usage

Run the project with:

**Using [docker](https://www.docker.com/):**
```sh
docker run -it {image_name}
```
**Using [nuget](https://docs.microsoft.com/en-us/dotnet/csharp/):**
```sh
dotnet run
```

### Testing

 uses the {__test_framework__} test framework. Run the test suite with:

**Using [nuget](https://docs.microsoft.com/en-us/dotnet/csharp/):**
```sh
dotnet test
```

---

## Roadmap

- [X] **`Task 1`**: <strike>Implement feature one.</strike>
- [ ] **`Task 2`**: Implement feature two.
- [ ] **`Task 3`**: Implement feature three.

---

## Contributing

- **💬 [Join the Discussions](https://LOCAL///discussions)**: Share your insights, provide feedback, or ask questions.
- **🐛 [Report Issues](https://LOCAL///issues)**: Submit bugs found or log feature requests for the `` project.
- **💡 [Submit Pull Requests](https://LOCAL///blob/main/CONTRIBUTING.md)**: Review open PRs, and submit your own PRs.

<details closed>
<summary>Contributing Guidelines</summary>

1. **Fork the Repository**: Start by forking the project repository to your LOCAL account.
2. **Clone Locally**: Clone the forked repository to your local machine using a git client.
   ```sh
   git clone .
   ```
3. **Create a New Branch**: Always work on a new branch, giving it a descriptive name.
   ```sh
   git checkout -b new-feature-x
   ```
4. **Make Your Changes**: Develop and test your changes locally.
5. **Commit Your Changes**: Commit with a clear message describing your updates.
   ```sh
   git commit -m 'Implemented new feature x.'
   ```
6. **Push to LOCAL**: Push the changes to your forked repository.
   ```sh
   git push origin new-feature-x
   ```
7. **Submit a Pull Request**: Create a PR against the original project repository. Clearly describe the changes and their motivations.
8. **Review**: Once your PR is reviewed and approved, it will be merged into the main branch. Congratulations on your contribution!
</details>

<details closed>
<summary>Contributor Graph</summary>
<br>
<p align="left">
   <a href="https://LOCAL{///}graphs/contributors">
      <img src="https://contrib.rocks/image?repo=/">
   </a>
</p>
</details>

---

## License

 is protected under the [LICENSE](https://choosealicense.com/licenses) License. For more details, refer to the [LICENSE](https://choosealicense.com/licenses/) file.

---

## Acknowledgments

- Credit `contributors`, `inspiration`, `references`, etc.

<div align="right">

[![][back-to-top]](#top)

</div>


[back-to-top]: https://img.shields.io/badge/-BACK_TO_TOP-151515?style=flat-square


---
