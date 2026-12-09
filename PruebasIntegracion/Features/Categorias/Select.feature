@categorias @select
Feature: Categorías Select
  Operación Select de Categorías mediante interfaz web (POM) sobre biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  Scenario: Listar todas las categorías activas
    Given que existe al menos una categoría activa registrada en la base de datos
    When solicito el listado de todas las categorías
    Then el sistema debe devolver al menos una categoría activa
