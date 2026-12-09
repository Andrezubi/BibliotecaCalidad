@autores @delete
Feature: Autores Delete
  Operación Delete del servicio AuthorService sobre biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  Scenario: Eliminar lógicamente un autor existente
    Given que existe un autor activo registrado previamente
    When elimino el autor de la base de datos
    Then la eliminación del autor debe ser exitosa y el autor debe quedar inactivo
