Feature: Gestión de Categorías con Pruebas de Integración
  Validar las operaciones CRUD del servicio CategoryService y su persistencia
  en la base de datos de pruebas biblioteca_test.

  Background:
    Given que la base de datos de pruebas está disponible

  # -------------------------
  #      INSERT (2 Happy Path, 1 Unhappy Path)
  # -------------------------
  Scenario Outline: Registrar una nueva categoría correctamente
    Given que se tienen los datos de una nueva categoría con nombre "<nombre>" y descripción "<descripcion>"
    When guardo la categoría en la base de datos
    Then el sistema debe devolver un Id de categoría válido
    And la categoría con nombre "<nombre>" debe existir activa en la base de datos

    Examples:
      | nombre           | descripcion                        |
      | Ciencia Ficción  | Narrativa especulativa y futurista |
      | Historia Antigua | Textos sobre civilizaciones        |

  Scenario: Intentar registrar una categoría con nombre vacío
    Given que se tienen los datos de una nueva categoría con nombre "" y descripción "Descripción sin nombre"
    When intento guardar la categoría en la base de datos
    Then el sistema debe rechazar el registro de la categoría por nombre obligatorio

  # -------------------------
  #      UPDATE (2 Happy Path, 1 Unhappy Path)
  # -------------------------
  Scenario Outline: Actualizar una categoría existente correctamente
    Given que existe una categoría activa registrada previamente
    When actualizo la categoría con nombre "<nuevoNombre>" y descripción "<nuevaDescripcion>"
    Then la categoría debe actualizarse correctamente en la base de datos con nombre "<nuevoNombre>" y descripción "<nuevaDescripcion>"

    Examples:
      | nuevoNombre     | nuevaDescripcion              |
      | Ensayo Crítico  | Análisis literario y cultural |
      | Poesía Moderna  | Antologías poéticas recientes |

  Scenario: Intentar actualizar una categoría con un nombre ya existente
    Given que existen dos categorías activas registradas previamente
    When intento actualizar la primera categoría con el nombre de la segunda categoría
    Then el sistema debe rechazar la actualización de la categoría por nombre duplicado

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
