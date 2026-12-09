@categorias @update
Feature: Categorías Update
  Operación Update del servicio CategoryService sobre biblioteca_test mediante matriz Pairwise (36 casos).

  Background:
    Given que la base de datos de pruebas está disponible

  @pairwise
  Scenario Outline: <caso>
    Given que existe una categoría activa registrada previamente
    And que preparo los datos Pairwise de categoría con nombre "<nombre>" y descripción "<descripcion>"
    When ejecuto la actualización Pairwise de la categoría
    Then la actualización Pairwise de la categoría debe ser "<resultado>"

    Examples:
      | caso          | nombre | descripcion | resultado |
      | CAT-UPD-PW-01 | Vacío  | null        | Rechazado |
      | CAT-UPD-PW-02 | Vacío  | Vacío       | Rechazado |
      | CAT-UPD-PW-03 | Vacío  | A           | Rechazado |
      | CAT-UPD-PW-04 | Vacío  | A×499       | Rechazado |
      | CAT-UPD-PW-05 | Vacío  | A×500       | Rechazado |
      | CAT-UPD-PW-06 | Vacío  | A×501       | Rechazado |
      | CAT-UPD-PW-07 | A      | null        | Aceptado  |
      | CAT-UPD-PW-08 | A      | Vacío       | Aceptado  |
      | CAT-UPD-PW-09 | A      | A           | Aceptado  |
      | CAT-UPD-PW-10 | A      | A×499       | Aceptado  |
      | CAT-UPD-PW-11 | A      | A×500       | Aceptado  |
      | CAT-UPD-PW-12 | A      | A×501       | Rechazado |
      | CAT-UPD-PW-13 | AB     | null        | Aceptado  |
      | CAT-UPD-PW-14 | AB     | Vacío       | Aceptado  |
      | CAT-UPD-PW-15 | AB     | A           | Aceptado  |
      | CAT-UPD-PW-16 | AB     | A×499       | Aceptado  |
      | CAT-UPD-PW-17 | AB     | A×500       | Aceptado  |
      | CAT-UPD-PW-18 | AB     | A×501       | Rechazado |
      | CAT-UPD-PW-19 | A×49   | null        | Aceptado  |
      | CAT-UPD-PW-20 | A×49   | Vacío       | Aceptado  |
      | CAT-UPD-PW-21 | A×49   | A           | Aceptado  |
      | CAT-UPD-PW-22 | A×49   | A×499       | Aceptado  |
      | CAT-UPD-PW-23 | A×49   | A×500       | Aceptado  |
      | CAT-UPD-PW-24 | A×49   | A×501       | Rechazado |
      | CAT-UPD-PW-25 | A×50   | null        | Aceptado  |
      | CAT-UPD-PW-26 | A×50   | Vacío       | Aceptado  |
      | CAT-UPD-PW-27 | A×50   | A           | Aceptado  |
      | CAT-UPD-PW-28 | A×50   | A×499       | Aceptado  |
      | CAT-UPD-PW-29 | A×50   | A×500       | Aceptado  |
      | CAT-UPD-PW-30 | A×50   | A×501       | Rechazado |
      | CAT-UPD-PW-31 | A×51   | null        | Rechazado |
      | CAT-UPD-PW-32 | A×51   | Vacío       | Rechazado |
      | CAT-UPD-PW-33 | A×51   | A           | Rechazado |
      | CAT-UPD-PW-34 | A×51   | A×499       | Rechazado |
      | CAT-UPD-PW-35 | A×51   | A×500       | Rechazado |
      | CAT-UPD-PW-36 | A×51   | A×501       | Rechazado |
