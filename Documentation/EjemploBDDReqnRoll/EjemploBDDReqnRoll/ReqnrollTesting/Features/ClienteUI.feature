Feature: Gestión Clientes en la UI
  Como usuario del sistema
  Quiero visualizar la lista de clientes
  Para gestionar sus datos desde la interfaz web

  Background:
    Given que el navegador está abierto

  Scenario: Mostrar el listado de clientes en la página Index
    When navego a la página de listado de clientes
    Then debe mostrarse la tabla de clientes
    And la tabla debe contener al menos un registro
    And cada registro debe mostrar enlaces para Editar y Eliminar

    Scenario: Insertar un nuevo cliente desde la página Create
    When navego a la página de listado de clientes
    And hago clic en el botón Nuevo Cliente
    And ingreso el CI/NIT "12345678"
    And ingreso la Razon Social "Cliente de Prueba Selenium"
    And hago clic en Guardar
    Then debe volver al listado de clientes
    And debe aparecer un registro con CI/NIT "12345678" y Razon Social "Cliente de Prueba Selenium"
