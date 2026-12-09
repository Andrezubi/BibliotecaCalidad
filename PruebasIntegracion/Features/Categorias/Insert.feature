@categorias @insert
Feature: Categorías Insert
  Operación Insert del servicio CategoryService sobre biblioteca_test mediante matriz Pairwise (36 casos).

  Background:
    Given que la base de datos de pruebas está disponible

  @pairwise
  Scenario Outline: <caso>
    Given que preparo los datos Pairwise de categoría con nombre "<nombre>" y descripción "<descripcion>"
    When ejecuto el registro Pairwise de la categoría
    Then el registro Pairwise de la categoría debe ser "<resultado>"

    Examples:
      | caso          | nombre | descripcion | resultado |
      | CAT-INS-PW-01 | Vacío  | null        | Rechazado |
      | CAT-INS-PW-02 | Vacío  | Vacío       | Rechazado |
      | CAT-INS-PW-03 | Vacío  | A           | Rechazado |
      | CAT-INS-PW-04 | Vacío  | A×499       | Rechazado |
      | CAT-INS-PW-05 | Vacío  | A×500       | Rechazado |
      | CAT-INS-PW-06 | Vacío  | A×501       | Rechazado |
      | CAT-INS-PW-07 | A      | null        | Aceptado  |
      | CAT-INS-PW-08 | A      | Vacío       | Aceptado  |
      | CAT-INS-PW-09 | A      | A           | Aceptado  |
      | CAT-INS-PW-10 | A      | A×499       | Aceptado  |
      | CAT-INS-PW-11 | A      | A×500       | Aceptado  |
      | CAT-INS-PW-12 | A      | A×501       | Rechazado |
      | CAT-INS-PW-13 | AB     | null        | Aceptado  |
      | CAT-INS-PW-14 | AB     | Vacío       | Aceptado  |
      | CAT-INS-PW-15 | AB     | A           | Aceptado  |
      | CAT-INS-PW-16 | AB     | A×499       | Aceptado  |
      | CAT-INS-PW-17 | AB     | A×500       | Aceptado  |
      | CAT-INS-PW-18 | AB     | A×501       | Rechazado |
      | CAT-INS-PW-19 | A×49   | null        | Aceptado  |
      | CAT-INS-PW-20 | A×49   | Vacío       | Aceptado  |
      | CAT-INS-PW-21 | A×49   | A           | Aceptado  |
      | CAT-INS-PW-22 | A×49   | A×499       | Aceptado  |
      | CAT-INS-PW-23 | A×49   | A×500       | Aceptado  |
      | CAT-INS-PW-24 | A×49   | A×501       | Rechazado |
      | CAT-INS-PW-25 | A×50   | null        | Aceptado  |
      | CAT-INS-PW-26 | A×50   | Vacío       | Aceptado  |
      | CAT-INS-PW-27 | A×50   | A           | Aceptado  |
      | CAT-INS-PW-28 | A×50   | A×499       | Aceptado  |
      | CAT-INS-PW-29 | A×50   | A×500       | Aceptado  |
      | CAT-INS-PW-30 | A×50   | A×501       | Rechazado |
      | CAT-INS-PW-31 | A×51   | null        | Rechazado |
      | CAT-INS-PW-32 | A×51   | Vacío       | Rechazado |
      | CAT-INS-PW-33 | A×51   | A           | Rechazado |
      | CAT-INS-PW-34 | A×51   | A×499       | Rechazado |
      | CAT-INS-PW-35 | A×51   | A×500       | Rechazado |
      | CAT-INS-PW-36 | A×51   | A×501       | Rechazado |
