@categorias
Feature: Gestión de Categorías con Pruebas de Integración
  Validar las operaciones SELECT y DELETE del servicio CategoryService y su persistencia
  en la base de datos de pruebas biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  # -------------------------
  #      SELECT (Happy Path)
  # -------------------------
  Scenario: Listar todas las categorías activas
    Given que existe al menos una categoría activa registrada en la base de datos
    When solicito el listado de todas las categorías
    Then el sistema debe devolver al menos una categoría activa

  # -------------------------
  #      DELETE (Happy Path)
  # -------------------------
  Scenario: Eliminar lógicamente una categoría existente
    Given que existe una categoría activa registrada previamente
    When elimino la categoría de la base de datos
    Then la eliminación de la categoría debe ser exitosa y la categoría debe quedar inactiva
