using EjemploBDDReqnRoll.Models;
using EjemploBDDReqnRoll.Repository;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using Reqnroll;
using System;
using System.Data;

namespace ReqnrollTesting.StepDefinitions
{
    [Binding]
    public class GestionDeClientesConPruebasDeIntegracionStepDefinitions
    {
        private readonly string connectionString;

        private ClienteRepository repo;
        private Cliente clienteInsertado;
        private short clienteId;
        private System.Data.DataTable resultadoTabla;
        private List<Cliente> clientesList = new List<Cliente>();
        private List<short> idsInsertados = new List<short>();

        public GestionDeClientesConPruebasDeIntegracionStepDefinitions()
        {
            var configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json")
               .Build();

            connectionString = configuration.GetConnectionString("MySqlBdVenta")!;
            repo = new ClienteRepository(connectionString);
        }

        // ---------------------------------------------------
        // BACKGROUND
        // ---------------------------------------------------
        [Given("que la base de datos está disponible")]
        public void GivenQueLaBaseDeDatosEstaDisponible()
        {
            using var conn = new MySqlConnection(connectionString);
            conn.Open();

            // Si no lanza excepción, asumimos que la BD funciona.
            Assert.True(conn.State == ConnectionState.Open);
        }

        // ---------------------------------------------------
        // SCENARIO: INSERT
        // ---------------------------------------------------
        [Given(@"que se tiene un nuevo cliente con CiNit ""(.*)"" y razon social ""(.*)""")]
        public void GivenQuePreparoUnNuevoCliente(string ciNit, string razonSocial)
        {
            clienteInsertado = new Cliente
            {
                CiNit = ciNit,
                RazonSocial = razonSocial
            };

            clientesList.Add(clienteInsertado);
            Assert.NotNull(clienteInsertado);
        }

        [When("guardo el cliente en la base de datos")]
        public void WhenGuardoElClienteEnLaBaseDeDatos()
        {
            clienteId = repo.Insert(clienteInsertado);
        }

        [Then("el sistema debe devolver un Id válido")]
        public void ThenElSistemaDebeDevolverUnIdValido()
        {
            Assert.True(clienteId > 0, "El Id devuelto debe ser mayor a 0.");
        }

        [Then(@"el cliente con CiNit ""(.*)"" debe existir en la base de datos")]
        public void ThenElClienteDebeExistirEnLaBaseDeDatos(string ciNit)
        {
            var cliente = repo.GetById(clienteId);

            Assert.NotNull(cliente);
            Assert.Equal(ciNit, cliente.CiNit);
        }


        // ---------------------------------------------------
        // SCENARIO: INSERT MULTIPLES
        // ---------------------------------------------------
        [Given("que tengo varios clientes con CiNit {string} y razon social {string}")]
        public void GivenQueTengoVariosClientesConCiNitYRazonSocial(string ciNit, string razonSocial)
        {
            clienteInsertado = new Cliente
            {
                CiNit = ciNit,
                RazonSocial = razonSocial
            };
            clientesList.Add(clienteInsertado);
            Assert.NotNull(clienteInsertado);
        }

        [When("guardo todos esos clientes en la base de datos")]
        public void WhenGuardoTodosEsosClientesEnLaBaseDeDatos()
        {
            foreach (var item in clientesList)
            {
                short id = repo.Insert(item);
                idsInsertados.Add(id);
            }
        }

        [Then("la respuesta debe ser exitosa")]
        public void ThenLaRespuestaDebeSerExitosa()
        {
            Assert.NotEmpty(idsInsertados);

            foreach (var id in idsInsertados)
            {
                Assert.True(id > 0, $"El Insert devolvió un Id inválido: {id}");

                // Validar realmente que el cliente existe en la BD
                var clienteBD = repo.GetById(id);
                Assert.NotNull(clienteBD);
                Assert.True(clienteBD.Id > 0, "El Id recuperado no es válido.");
            }
        }

        // ---------------------------------------------------
        // SCENARIO: SELECT ALL
        // ---------------------------------------------------
        [Given("que existen varios clientes registrados")]
        public void GivenQueExistenVariosClientesRegistrados()
        {
            repo.Insert(new Cliente { CiNit = "900001", RazonSocial = "C1" });
            repo.Insert(new Cliente { CiNit = "900002", RazonSocial = "C2" });
            repo.Insert(new Cliente { CiNit = "900003", RazonSocial = "C3" });
        }
        [When("solicito el listado de todos los clientes")]
        public void WhenSolicitoElListadoDeClientes()
        {
            resultadoTabla = repo.Select();
        }

        [Then("el sistema debe devolver al menos un registro")]
        public void ThenElSistemaDebeDevolverAlMenosUnRegistro()
        {
            Assert.NotNull(resultadoTabla);
            Assert.True(resultadoTabla.Rows.Count > 0, "Select() debe devolver registros.");
        }

    }
}
