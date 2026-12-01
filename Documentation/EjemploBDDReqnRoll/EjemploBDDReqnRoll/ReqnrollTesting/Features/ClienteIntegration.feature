Feature: Gestión de Clientes con Pruebas de Integración
  Validar el comportamiento de las operaciones CRUD del repositorio ClienteRepository 
  contra la base de datos bdventa a través de pruebas de Integración.
  Background:
    Given que la base de datos está disponible
  # -------------------------
  #      INSERT
  # -------------------------
  Scenario: Registrar un nuevo mmmcliente correctamente
    Given que se tiene un nuevo cliente con CiNit "111111" y razon social "Empresa Uno"
    When guardo el cliente en la base de datos
    Then el sistema debe devolver un Id válido
    And el cliente con CiNit "111111" debe existir en la base de datos

  # -------------------------
  #      INSERT MULTIPLES
  # -------------------------
  Scenario Outline: Registrar varios Clientes correctamente
    Given que tengo varios clientes con CiNit "<ciNit>" y razon social "<razonSocial>"
    When guardo todos esos clientes en la base de datos
    Then la respuesta debe ser exitosa
   
   Examples: 
   | ciNit | razonSocial |
   | 100000|Empresa Multiple 1|
   | 200000|Empresa Multiple 2|
   | 300000|Empresa Multiple 3|
   | 400000|Empresa Multiple 4|

  # -------------------------
  #       SELECT ALL
  # -------------------------
  Scenario: Listar todos los clientes
    Given que existen varios clientes registrados
    When solicito el listado de todos los clientes
    Then el sistema debe devolver al menos un registro
