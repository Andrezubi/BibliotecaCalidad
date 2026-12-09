@autores @update
Feature: Autores Update
  Operación Update del servicio AuthorService sobre biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  Scenario Outline: Actualizar un autor existente correctamente
    Given que existe un autor activo registrado previamente
    When actualizo el autor con nombre "<nuevoNombre>" y apellido "<nuevoApellido>"
    Then el autor debe actualizarse correctamente en la base de datos con nombre "<nuevoNombre>" y apellido "<nuevoApellido>"

    Examples:
      | nuevoNombre | nuevoApellido |
      | Mario       | Vargas        |
      | Julio       | Cortázar      |

  Scenario: Intentar actualizar un autor con nombre vacío
    Given que existe un autor activo registrado previamente
    When intento actualizar el autor con nombre "" y apellido "Actualizado"
    Then el sistema debe rechazar la actualización del autor y mantener sus datos originales

  # Matriz Pairwise del informe de caja negra: N1..N9 x A1..A9.
  # A*49, A*50, A*51: repetir A; [vacio], [null], [espacio]: valores literales.
  # Los espacios externos se recortan según la regla de negocio documentada.
  @pairwise
  Scenario Outline: Update Pairwise <caso>
    Given que existe un autor activo registrado previamente
    And que preparo los datos Pairwise de autor con nombre "<nombre>" y apellido "<apellido>"
    When ejecuto la actualización Pairwise del autor
    Then la actualización Pairwise debe ser "<resultado>" con errores "<errores>"

    Examples:
      | caso  | nombre                    | apellido                | resultado | errores            |
      | N1-A1 | J                         | P                       | Aceptado  | ninguno            |
      | N1-A2 | J                         | Pé                      | Aceptado  | ninguno            |
      | N1-A3 | J                         | A*49                    | Aceptado  | ninguno            |
      | N1-A4 | J                         | A*50                    | Aceptado  | ninguno            |
      | N1-A5 | J                         | [espacio]Pérez[espacio] | Aceptado  | ninguno            |
      | N1-A6 | J                         | [vacio]                 | Rechazado | LastName           |
      | N1-A7 | J                         | A*51                    | Rechazado | LastName           |
      | N1-A8 | J                         | [null]                  | Rechazado | LastName           |
      | N1-A9 | J                         | [espacio]               | Rechazado | LastName           |
      | N2-A1 | Jo                        | P                       | Aceptado  | ninguno            |
      | N2-A2 | Jo                        | Pé                      | Aceptado  | ninguno            |
      | N2-A3 | Jo                        | A*49                    | Aceptado  | ninguno            |
      | N2-A4 | Jo                        | A*50                    | Aceptado  | ninguno            |
      | N2-A5 | Jo                        | [espacio]Pérez[espacio] | Aceptado  | ninguno            |
      | N2-A6 | Jo                        | [vacio]                 | Rechazado | LastName           |
      | N2-A7 | Jo                        | A*51                    | Rechazado | LastName           |
      | N2-A8 | Jo                        | [null]                  | Rechazado | LastName           |
      | N2-A9 | Jo                        | [espacio]               | Rechazado | LastName           |
      | N3-A1 | A*49                      | P                       | Aceptado  | ninguno            |
      | N3-A2 | A*49                      | Pé                      | Aceptado  | ninguno            |
      | N3-A3 | A*49                      | A*49                    | Aceptado  | ninguno            |
      | N3-A4 | A*49                      | A*50                    | Aceptado  | ninguno            |
      | N3-A5 | A*49                      | [espacio]Pérez[espacio] | Aceptado  | ninguno            |
      | N3-A6 | A*49                      | [vacio]                 | Rechazado | LastName           |
      | N3-A7 | A*49                      | A*51                    | Rechazado | LastName           |
      | N3-A8 | A*49                      | [null]                  | Rechazado | LastName           |
      | N3-A9 | A*49                      | [espacio]               | Rechazado | LastName           |
      | N4-A1 | A*50                      | P                       | Aceptado  | ninguno            |
      | N4-A2 | A*50                      | Pé                      | Aceptado  | ninguno            |
      | N4-A3 | A*50                      | A*49                    | Aceptado  | ninguno            |
      | N4-A4 | A*50                      | A*50                    | Aceptado  | ninguno            |
      | N4-A5 | A*50                      | [espacio]Pérez[espacio] | Aceptado  | ninguno            |
      | N4-A6 | A*50                      | [vacio]                 | Rechazado | LastName           |
      | N4-A7 | A*50                      | A*51                    | Rechazado | LastName           |
      | N4-A8 | A*50                      | [null]                  | Rechazado | LastName           |
      | N4-A9 | A*50                      | [espacio]               | Rechazado | LastName           |
      | N5-A1 | [espacio]Gabriel[espacio] | P                       | Aceptado  | ninguno            |
      | N5-A2 | [espacio]Gabriel[espacio] | Pé                      | Aceptado  | ninguno            |
      | N5-A3 | [espacio]Gabriel[espacio] | A*49                    | Aceptado  | ninguno            |
      | N5-A4 | [espacio]Gabriel[espacio] | A*50                    | Aceptado  | ninguno            |
      | N5-A5 | [espacio]Gabriel[espacio] | [espacio]Pérez[espacio] | Aceptado  | ninguno            |
      | N5-A6 | [espacio]Gabriel[espacio] | [vacio]                 | Rechazado | LastName           |
      | N5-A7 | [espacio]Gabriel[espacio] | A*51                    | Rechazado | LastName           |
      | N5-A8 | [espacio]Gabriel[espacio] | [null]                  | Rechazado | LastName           |
      | N5-A9 | [espacio]Gabriel[espacio] | [espacio]               | Rechazado | LastName           |
      | N6-A1 | [vacio]                   | P                       | Rechazado | FirstName          |
      | N6-A2 | [vacio]                   | Pé                      | Rechazado | FirstName          |
      | N6-A3 | [vacio]                   | A*49                    | Rechazado | FirstName          |
      | N6-A4 | [vacio]                   | A*50                    | Rechazado | FirstName          |
      | N6-A5 | [vacio]                   | [espacio]Pérez[espacio] | Rechazado | FirstName          |
      | N6-A6 | [vacio]                   | [vacio]                 | Rechazado | FirstName,LastName |
      | N6-A7 | [vacio]                   | A*51                    | Rechazado | FirstName,LastName |
      | N6-A8 | [vacio]                   | [null]                  | Rechazado | FirstName,LastName |
      | N6-A9 | [vacio]                   | [espacio]               | Rechazado | FirstName,LastName |
      | N7-A1 | A*51                      | P                       | Rechazado | FirstName          |
      | N7-A2 | A*51                      | Pé                      | Rechazado | FirstName          |
      | N7-A3 | A*51                      | A*49                    | Rechazado | FirstName          |
      | N7-A4 | A*51                      | A*50                    | Rechazado | FirstName          |
      | N7-A5 | A*51                      | [espacio]Pérez[espacio] | Rechazado | FirstName          |
      | N7-A6 | A*51                      | [vacio]                 | Rechazado | FirstName,LastName |
      | N7-A7 | A*51                      | A*51                    | Rechazado | FirstName,LastName |
      | N7-A8 | A*51                      | [null]                  | Rechazado | FirstName,LastName |
      | N7-A9 | A*51                      | [espacio]               | Rechazado | FirstName,LastName |
      | N8-A1 | [null]                    | P                       | Rechazado | FirstName          |
      | N8-A2 | [null]                    | Pé                      | Rechazado | FirstName          |
      | N8-A3 | [null]                    | A*49                    | Rechazado | FirstName          |
      | N8-A4 | [null]                    | A*50                    | Rechazado | FirstName          |
      | N8-A5 | [null]                    | [espacio]Pérez[espacio] | Rechazado | FirstName          |
      | N8-A6 | [null]                    | [vacio]                 | Rechazado | FirstName,LastName |
      | N8-A7 | [null]                    | A*51                    | Rechazado | FirstName,LastName |
      | N8-A8 | [null]                    | [null]                  | Rechazado | FirstName,LastName |
      | N8-A9 | [null]                    | [espacio]               | Rechazado | FirstName,LastName |
      | N9-A1 | [espacio]                 | P                       | Rechazado | FirstName          |
      | N9-A2 | [espacio]                 | Pé                      | Rechazado | FirstName          |
      | N9-A3 | [espacio]                 | A*49                    | Rechazado | FirstName          |
      | N9-A4 | [espacio]                 | A*50                    | Rechazado | FirstName          |
      | N9-A5 | [espacio]                 | [espacio]Pérez[espacio] | Rechazado | FirstName          |
      | N9-A6 | [espacio]                 | [vacio]                 | Rechazado | FirstName,LastName |
      | N9-A7 | [espacio]                 | A*51                    | Rechazado | FirstName,LastName |
      | N9-A8 | [espacio]                 | [null]                  | Rechazado | FirstName,LastName |
      | N9-A9 | [espacio]                 | [espacio]               | Rechazado | FirstName,LastName |
