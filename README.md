# 🔐 Reqnroll Playwright Login Demo

Este proyecto demuestra cómo automatizar el flujo de login de [the-internet.herokuapp.com](https://the-internet.herokuapp.com/login) usando:

- ✅ [Reqnroll](https://reqnroll.net) (el sucesor moderno de SpecFlow)
- ✅ [Playwright for .NET](https://playwright.dev/dotnet/)
- ✅ Gherkin (BDD) con `Scenario Outline`
- ✅ Page Object Model (POM)
- ✅ NUnit como motor de pruebas

---

## 🚀 Estructura del proyecto

```plaintext
ReqnrollLoginDemo/
├── Features/
│   └── Login.feature                  # Escenarios BDD en Gherkin
├── StepDefinitions/
│   └── LoginSteps.cs                 # Implementación de los pasos
├── Pages/
│   └── LoginPage.cs                  # Page Object del formulario de login
├── Drivers/
│   └── PlaywrightDriver.cs          # Servicio para manejar IPage de Playwright
├── Hooks/
│   └── PlaywrightHooks.cs           # Inicializa y cierra el navegador por escenario
├── ReqnrollLoginDemo.csproj          # Archivo del proyecto
├── app.config                         # Configuración adicional
└── README.md                          # Este archivo
```

## Simula dos escenarios de login:

| username | password             | message                        |
|----------|----------------------|--------------------------------|
| tomsmith | SuperSecretPassword! | You logged into a secure area! |
| carlos   | wrongpass            | Your username is invalid!      |


¿Por qué usar Reqnroll + Playwright?
* ✅ Reqnroll es el sucesor moderno de SpecFlow (BDD para .NET)
* ✅ Playwright ofrece una API moderna, rápida y estable
* ✅ Ideal para proyectos nuevos con .NET 6/7/8+
* ✅ Permite pruebas paralelas, capturas de pantalla, trazas y más

## Créditos
> Demo creado por Carlos Ruiz
>> Líder Técnico QA
