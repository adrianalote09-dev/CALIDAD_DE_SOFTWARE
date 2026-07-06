using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace TIENDA_TEST_ADRI.Tests
{
    /// <summary>
    /// Pruebas Funcionales - SGT Software de Gestión de Tiendas
    /// Herramienta: Selenium WebDriver con xUnit
    /// Módulo evaluado: Login y Productos
    /// </summary>
    public class UnitTest1 : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl = "https://localhost:7222";

        public UnitTest1()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        // ============================================================
        // CASO DE PRUEBA 1: Login con credenciales válidas
        // Datos de entrada: Email=admin@sgt.com, Password=admin123
        // Resultado esperado: Redirección a inicio, muestra nombre usuario
        // ============================================================
        [Fact]
        public void CP01_Login_Credenciales_Validas()
        {
            // Arrange - Navegar a login
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");

            // Act - Ingresar credenciales correctas
            _driver.FindElement(By.Id("Email")).SendKeys("admin@sgt.com");
            _driver.FindElement(By.Id("Password")).SendKeys("admin123");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Assert - Debe redirigir al inicio
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => !d.Url.Contains("/Account/Login"));

            var body = _driver.FindElement(By.TagName("body")).Text;
            Assert.Contains("Administrador", body);
        }

        // ============================================================
        // CASO DE PRUEBA 2: Login con contraseña incorrecta
        // Datos de entrada: Email=admin@sgt.com, Password=incorrecta123
        // Resultado esperado: Permanece en login, muestra error
        // ============================================================
        [Fact]
        public void CP02_Login_Contrasena_Incorrecta()
        {
            // Arrange
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");

            // Act - Ingresar contraseña incorrecta
            _driver.FindElement(By.Id("Email")).SendKeys("admin@sgt.com");
            _driver.FindElement(By.Id("Password")).SendKeys("incorrecta123");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Assert - Permanece en login y muestra error
            Assert.Contains("/Account/Login", _driver.Url);

            var error = _driver.FindElement(By.CssSelector(".text-danger"));
            Assert.Contains("incorrectos", error.Text);
        }

        // ============================================================
        // CASO DE PRUEBA 3: Login con campos vacíos
        // Datos de entrada: Email="", Password=""
        // Resultado esperado: No navega, muestra validación
        // ============================================================
        [Fact]
        public void CP03_Login_Campos_Vacios()
        {
            // Arrange
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");

            // Act - Click sin llenar nada
            _driver.FindElement(By.Id("Email")).Clear();
            _driver.FindElement(By.Id("Password")).Clear();
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Assert - Permanece en login
            Assert.Contains("/Account/Login", _driver.Url);

            // Debe haber mensajes de validación
            var errores = _driver.FindElements(By.CssSelector(".field-validation-error, .text-danger"));
            Assert.True(errores.Count > 0, "Debe mostrar errores de validación");
        }

        // ============================================================
        // CASO DE PRUEBA 4: Ver catálogo de productos (requiere login)
        // Resultado esperado: Muestra lista de productos
        // ============================================================
        [Fact]
        public void CP04_Ver_Catalogo_Productos()
        {
            // Arrange - Login primero
            LoginComoAdmin();

            // Act - Ir a productos
            _driver.Navigate().GoToUrl($"{_baseUrl}/Productos");

            // Assert - Debe mostrar el catálogo
            var titulo = _driver.FindElement(By.TagName("h2")).Text;
            Assert.Contains("Catálogo", titulo);

            var productos = _driver.FindElements(By.CssSelector(".card.h-100"));
            Assert.True(productos.Count > 0, "Debe haber productos en el catálogo");
        }

        // ============================================================
        // CASO DE PRUEBA 5: Buscar producto por nombre
        // Datos de entrada: buscar="Laptop"
        // Resultado esperado: Solo muestra productos con "Laptop"
        // ============================================================
        [Fact]
        public void CP05_Buscar_Producto()
        {
            // Arrange
            LoginComoAdmin();
            _driver.Navigate().GoToUrl($"{_baseUrl}/Productos");

            // Act - Buscar "Laptop"
            var campoBuscar = _driver.FindElement(By.Name("buscar"));
            campoBuscar.Clear();
            campoBuscar.SendKeys("Laptop");
            campoBuscar.SendKeys(Keys.Enter);

            // Esperar a que la URL refleje la búsqueda
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.Url.Contains("buscar"));

            // Assert
            var productos = _driver.FindElements(By.CssSelector(".card-title"));
            Assert.True(productos.Count > 0, "Debe encontrar al menos un producto");
            Assert.Contains("Laptop", productos[0].Text);
        }

        // ============================================================
        // CASO DE PRUEBA 6: Ver detalle de producto
        // Resultado esperado: Muestra precio, stock y botón comprar
        // ============================================================
        [Fact]
        public void CP06_Ver_Detalle_Producto()
        {
            // Arrange
            LoginComoAdmin();
            _driver.Navigate().GoToUrl($"{_baseUrl}/Productos");

            // Act - Click en primer "Ver Detalle"
            _driver.FindElement(By.CssSelector("a[href*='/Productos/Detalle']")).Click();

            // Assert
            var body = _driver.FindElement(By.TagName("body")).Text;
            Assert.Contains("Precio", body);
            Assert.Contains("Stock disponible", body);
            Assert.Contains("Comprar", body);
        }

        // ============================================================
        // MÉTODO AUXILIAR: Login como administrador
        // ============================================================
        private void LoginComoAdmin()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            _driver.FindElement(By.Id("Email")).SendKeys("admin@sgt.com");
            _driver.FindElement(By.Id("Password")).SendKeys("admin123");
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => !d.Url.Contains("/Account/Login"));
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
