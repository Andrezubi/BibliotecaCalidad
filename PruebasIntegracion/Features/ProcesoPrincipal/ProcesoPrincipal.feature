Feature: Proceso Principal de Préstamo, Devolución y Multa
  Validar el flujo completo de integración del proceso principal:
  creación de un préstamo (usuario sin préstamo pendiente y máximo 2 libros con copias disponibles),
  devolución atrasada de los libros prestados y generación automática de multa.

  Background:
    Given que la base de datos de pruebas está disponible

  Scenario: Flujo completo de préstamo, devolución atrasada y generación de multa
    Given que existe un lector activo sin préstamos pendientes
    And existen 2 libros con al menos una copia disponible cada uno
    When registro un préstamo para el lector con los 2 libros
    Then el préstamo debe crearse correctamente y las copias deben quedar en estado prestado
    When se registra la devolución de los libros con días de atraso
    Then las copias deben volver a estar disponibles, el préstamo debe completarse y se debe generar la multa correspondiente
