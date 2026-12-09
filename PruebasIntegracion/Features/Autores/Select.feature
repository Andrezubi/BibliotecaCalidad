@autores @select
Feature: Autores Select
  Operación Select del servicio AuthorService sobre biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  Scenario: Listar todos los autores activos
    Given que existe al menos un autor activo registrado en la base de datos
    When solicito el listado de todos los autores
    Then el sistema debe devolver al menos un autor activo
