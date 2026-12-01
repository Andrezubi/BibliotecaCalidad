Feature: Gestión de Autores con Pruebas de Integración
  Validar las operaciones CRUD del servicio AuthorService y su persistencia
  en la base de datos de pruebas biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  # -------------------------
  #      INSERT (2 Happy Path, 1 Unhappy Path)
  # -------------------------
  Scenario Outline: Registrar un nuevo autor correctamente
    Given que se tienen los datos de un nuevo autor con nombre "<nombre>" y apellido "<apellido>"
    When guardo el autor en la base de datos
    Then el sistema debe devolver un Id de autor válido
    And el autor con nombre "<nombre>" y apellido "<apellido>" debe existir activo en la base de datos

    Examples:
      | nombre  | apellido |
      | Gabriel | García   |
      | Isabel  | Allende  |

  Scenario: Intentar registrar un autor con nombre vacío
    Given que se tienen los datos de un nuevo autor con nombre "" y apellido "Borges"
    When intento guardar el autor en la base de datos
    Then el sistema debe rechazar el registro del autor por validación de datos

  # -------------------------
  #      UPDATE (2 Happy Path, 1 Unhappy Path)
  # -------------------------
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

  # -------------------------
  #      SELECT (Happy Path)
  # -------------------------
  Scenario: Listar todos los autores activos
    Given que existe al menos un autor activo registrado en la base de datos
    When solicito el listado de todos los autores
    Then el sistema debe devolver al menos un autor activo

  # -------------------------
  #      DELETE (Happy Path)
  # -------------------------
  Scenario: Eliminar lógicamente un autor existente
    Given que existe un autor activo registrado previamente
    When elimino el autor de la base de datos
    Then la eliminación del autor debe ser exitosa y el autor debe quedar inactivo
