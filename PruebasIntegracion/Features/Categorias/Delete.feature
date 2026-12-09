@categorias @delete
Feature: Categorías Delete
  Operación Delete de Categorías mediante interfaz web (POM) sobre biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  Scenario: Eliminar lógicamente una categoría existente
    Given que existe una categoría activa registrada previamente
    When elimino la categoría de la base de datos
    Then la eliminación de la categoría debe ser exitosa y la categoría debe quedar inactiva
