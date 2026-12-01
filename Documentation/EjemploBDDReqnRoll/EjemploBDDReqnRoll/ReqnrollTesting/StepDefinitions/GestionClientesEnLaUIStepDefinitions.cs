using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;

namespace ReqnrollTesting.StepDefinitions
{
    [Binding]
    public class GestionClientesEnLaUIStepDefinitions
    {
        private IWebDriver driver;
        private readonly string baseUrl = "http://localhost:5108";

        public GestionClientesEnLaUIStepDefinitions()
        {
        }

        // -----------------------
        // BACKGROUND
        // -----------------------
        [Given("que el navegador está abierto")]
        public void GivenQueElNavegadorEstaAbierto()
        {
            try
            {
                driver = new ChromeDriver();
            }
            catch (Exception ex)
            {
                throw new Exception("ERROR AL CREAR ChromeDriver --> " + ex.ToString());
            }

            Assert.NotNull(driver);
        }

        // -----------------------
        // SCENARIO
        // -----------------------
        [When("navego a la página de listado de clientes")]
        public void WhenNavegoALaPaginaListado()
        {
            driver.Navigate().GoToUrl($"{baseUrl}");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElement(By.TagName("h2")));
        }

        [Then("debe mostrarse la tabla de clientes")]
        public void ThenDebeMostrarseLaTabla()
        {
            var tabla = driver.FindElement(By.CssSelector("table.table"));
            Assert.NotNull(tabla);
        }

        [Then("la tabla debe contener al menos un registro")]
        public void ThenLaTablaDebeContenerUnRegistro()
        {
            var filas = driver.FindElements(By.CssSelector("table.table tbody tr"));
            Assert.True(filas.Count > 0, "La tabla no tiene registros.");
        }

        [Then("cada registro debe mostrar enlaces para Editar y Eliminar")]
        public void ThenCadaRegistroDebeMostrarEnlaces()
        {
            var filas = driver.FindElements(By.CssSelector("table.table tbody tr"));

            foreach (var fila in filas)
            {
                var editar = fila.FindElement(By.LinkText("Editar"));
                var eliminar = fila.FindElement(By.LinkText("Eliminar"));

                Assert.NotNull(editar);
                Assert.NotNull(eliminar);
            }
        }



        // -----------------------------------------
        // ABRIR CREATE 
        // -----------------------------------------
        [When("hago clic en el botón Nuevo Cliente")]
        public void WhenHagoClicEnNuevoCliente()
        {
            var botonNuevo = driver.FindElement(By.LinkText("Nuevo Cliente"));
            botonNuevo.Click();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElement(By.TagName("form")));
        }

        // -----------------------------------------
        // INGRESAR CI/NIT
        // -----------------------------------------
        [When(@"ingreso el CI/NIT ""(.*)""")]
        public void WhenIngresoCiNit(string ciNit)
        {
            var input = driver.FindElement(By.Id("ciNit"));
            input.Clear();
            input.SendKeys(ciNit);
        }

        // -----------------------------------------
        // INGRESAR RAZON SOCIAL
        // -----------------------------------------
        [When(@"ingreso la Razon Social ""(.*)""")]
        public void WhenIngresoRazonSocial(string razonSocial)
        {
            var input = driver.FindElement(By.Id("razonSocial"));
            input.Clear();
            input.SendKeys(razonSocial);
        }

        // -----------------------------------------
        // CLICK EN GUARDAR
        // -----------------------------------------
        [When("hago clic en Guardar")]
        public void WhenHagoClicEnGuardar()
        {
            var botonGuardar = driver.FindElement(By.CssSelector("button[type='submit']"));
            botonGuardar.Click();
        }

        // -----------------------------------------
        // VALIDAR QUE VUELVE A INDEX
        // -----------------------------------------
        [Then("debe volver al listado de clientes")]
        public void ThenDebeVolverAlListado()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElement(By.TagName("h2")));

            var titulo = driver.FindElement(By.TagName("h2")).Text;
            Assert.Contains("Lista de Clientes", titulo);
        }

        // -----------------------------------------
        // VALIDAR QUE EL NUEVO CLIENTE ESTÁ EN LA TABLA
        // -----------------------------------------
        [Then(@"debe aparecer un registro con CI/NIT ""(.*)"" y Razon Social ""(.*)""")]
        public void ThenDebeAparecerRegistro(string ciNit, string razonSocial)
        {
            var filas = driver.FindElements(By.CssSelector("table.table tbody tr"));
            Assert.True(filas.Count > 0, "No hay registros en la tabla luego de guardar.");

            bool encontrado = false;

            foreach (var fila in filas)
            {
                var columnas = fila.FindElements(By.TagName("td"));

                if (columnas.Count >= 2)
                {
                    var colCiNit = columnas[0].Text.Trim();
                    var colRazon = columnas[1].Text.Trim();

                    if (colCiNit == ciNit && colRazon == razonSocial)
                    {
                        encontrado = true;
                        break;
                    }
                }
            }

            Assert.True(encontrado, $"No se encontró el registro: {ciNit} - {razonSocial}");
        }


    }
}
