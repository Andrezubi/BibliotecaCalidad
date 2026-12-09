# TASK: Implementación completa de pruebas UI Based BDD + Gherkin para el CRUD de Categoría mediante Pairwise

## 1. Objetivo general

Implementar todas las pruebas automatizadas correspondientes al CRUD de la tabla `Category` dentro del proyecto `PruebasIntegracion`, utilizando **Behavior Driven Development (BDD), Gherkin y Page Object Model (POM)**.

Se deben implementar los escenarios de INSERT y UPDATE utilizando todos los casos definidos en la matriz Pairwise de Categoría, es decir, los 36 casos de prueba para cada operación.

Las pruebas deben seguir exactamente la arquitectura, organización, convenciones, tecnologías y metodología que actualmente utiliza el proyecto.

**IMPORTANTE:** Antes de realizar cualquier modificación, analizar detalladamente el proyecto y revisar cómo están implementadas las pruebas existentes para la tabla `Autor`, ya que deben utilizarse como referencia principal para implementar las pruebas de `Category`.

No se debe inventar una arquitectura nueva ni modificar innecesariamente la estructura existente.

---

## 2. Análisis obligatorio del proyecto antes de implementar

Antes de escribir o modificar código, realizar una revisión completa de la solución.

### 2.1. Revisar la estructura actual

Inspeccionar detalladamente:

- El proyecto `PruebasIntegracion`.
- La carpeta `Features`.
- La carpeta `StepDefinitions`.
- Las carpetas y archivos correspondientes a `Autor`.
- Las carpetas y archivos correspondientes a `Categoría`.
- Las pruebas del proceso principal.
- Las configuraciones de BDD y Gherkin.
- Las configuraciones de Selenium o la herramienta de automatización UI que utilice el proyecto.
- La implementación actual del patrón Page Object Model.
- Los archivos de configuración, inicialización y finalización de las pruebas.
- Los mecanismos actuales de conexión con la base de datos.
- Los mecanismos de autenticación y navegación utilizados por las pruebas.

### 2.2. Utilizar Autor como referencia

Revisar especialmente cómo está implementado el CRUD de `Autor`.

Identificar:

- Cómo están escritos los archivos `.feature`.
- Cómo están organizados los escenarios Gherkin.
- Cómo se implementan los Step Definitions.
- Cómo se utilizan los Page Objects.
- Cómo se localizan los elementos de la interfaz.
- Cómo se introducen los datos en los formularios.
- Cómo se realizan las operaciones INSERT, UPDATE, DELETE y SELECT.
- Cómo se comprueban los resultados.
- Cómo se manejan los mensajes de validación.
- Cómo se preparan los datos antes de ejecutar cada prueba.
- Cómo se limpian los datos después de cada escenario.
- Cómo se generan los reportes de ejecución.

**La implementación de Categoría debe mantener el mismo estilo y funcionamiento que Autor.**

Si existe un caso similar al que se necesita implementar, reutilizar su lógica y adaptar únicamente lo necesario.

No duplicar innecesariamente código ni introducir mecanismos diferentes a los que ya utiliza el proyecto.

### 2.3. Verificar el funcionamiento real de Categoría

Antes de implementar los escenarios:

- Revisar la interfaz de administración de categorías.
- Identificar los formularios de registro y actualización.
- Comprobar los nombres de los campos.
- Identificar los mensajes de validación.
- Verificar cómo se muestran los errores.
- Comprobar cómo se identifica una categoría registrada.
- Verificar cómo funciona la actualización.
- Comprobar las restricciones reales de la base de datos.
- Identificar cómo se diferencia una categoría activa de una inactiva.

Las pruebas deben ejecutarse a través de la interfaz de usuario, no directamente mediante consultas SQL o llamadas a los servicios del backend para simular las operaciones.

Se puede utilizar la base de datos para preparar o verificar información cuando corresponda, siguiendo los mecanismos existentes en el proyecto.

---

## 3. Estructura de carpetas que se debe conservar

Mantener la organización actual del proyecto.

La estructura de referencia es:

PruebasIntegracion/
│
├── Features/
│   ├── ProcesoPrincipal/
│   │   └── PrestamoDevolucionMulta.feature
│   │
│   ├── Autor/
│   │   ├── Insert.feature
│   │   ├── Update.feature
│   │   ├── Delete.feature
│   │   └── Select.feature
│   │
│   └── Categoria/
│       ├── Insert.feature
│       ├── Update.feature
│       ├── Delete.feature
│       └── Select.feature
│
├── StepDefinitions/
│   ├── ProcesoPrincipalSteps.cs
│   ├── AutorSteps.cs
│   └── CategoriaSteps.cs
│
└── [Demás archivos y carpetas existentes del proyecto]

Esta estructura es una referencia. Primero comprobar los nombres y ubicaciones reales antes de realizar cambios.

No eliminar, renombrar ni reorganizar archivos existentes.

Si el proyecto tiene una organización adicional para los Page Objects, conservarla y utilizarla.

---

## 4. Reglas de validación de la tabla Category

Las pruebas deben respetar las siguientes reglas funcionales:

### 4.1. Atributo Nombre

- Tipo: String / VARCHAR(50).
- Campo obligatorio.
- Longitud mínima: 1 carácter.
- Longitud máxima: 50 caracteres.
- No puede existir otra categoría activa con el mismo nombre.
- Los nombres duplicados deben rechazarse.
- La comparación de duplicados debe respetar el comportamiento real de la aplicación, incluyendo las reglas de mayúsculas y minúsculas definidas en el sistema.

### 4.2. Atributo Descripcion

- Tipo: String / VARCHAR(500).
- Campo opcional.
- Puede ser NULL.
- Puede estar vacío.
- Longitud máxima: 500 caracteres.
- Los valores superiores a 500 caracteres deben rechazarse.

---

## 5. Implementación de INSERT — 36 casos Pairwise

Modificar el archivo:

`Features/Categoria/Insert.feature`

Implementar los 36 casos de la matriz Pairwise proporcionada para Categoría.

**Cada combinación debe ejecutarse como un escenario de prueba independiente.**

No se deben agrupar los 36 casos en un único escenario que solamente compruebe una combinación.

Se deben utilizar escenarios Gherkin con nombres identificables, por ejemplo:

- CAT-INS-PW-01
- CAT-INS-PW-02
- CAT-INS-PW-03
- ...
- CAT-INS-PW-36

Cada escenario debe:

1. Preparar los datos de entrada correspondientes.
2. Acceder al formulario de registro de categorías.
3. Introducir el nombre y la descripción.
4. Ejecutar la acción de guardar.
5. Comprobar el resultado esperado.
6. Verificar que los registros aceptados se hayan guardado correctamente.
7. Verificar que los registros rechazados no se hayan guardado.
8. Limpiar los datos generados cuando corresponda.

### 5.1. Matriz Pairwise para INSERT

Utilizar exactamente estas 36 combinaciones:

| Caso | Nombre | Descripción | Resultado esperado |
|---|---|---|---|
| 01 | Vacío | null | Rechazado |
| 02 | Vacío | Vacío | Rechazado |
| 03 | Vacío | A | Rechazado |
| 04 | Vacío | A×499 | Rechazado |
| 05 | Vacío | A×500 | Rechazado |
| 06 | Vacío | A×501 | Rechazado |
| 07 | A | null | Aceptado |
| 08 | A | Vacío | Aceptado |
| 09 | A | A | Aceptado |
| 10 | A | A×499 | Aceptado |
| 11 | A | A×500 | Aceptado |
| 12 | A | A×501 | Rechazado |
| 13 | AB | null | Aceptado |
| 14 | AB | Vacío | Aceptado |
| 15 | AB | A | Aceptado |
| 16 | AB | A×499 | Aceptado |
| 17 | AB | A×500 | Aceptado |
| 18 | AB | A×501 | Rechazado |
| 19 | A×49 | null | Aceptado |
| 20 | A×49 | Vacío | Aceptado |
| 21 | A×49 | A | Aceptado |
| 22 | A×49 | A×499 | Aceptado |
| 23 | A×49 | A×500 | Aceptado |
| 24 | A×49 | A×501 | Rechazado |
| 25 | A×50 | null | Aceptado |
| 26 | A×50 | Vacío | Aceptado |
| 27 | A×50 | A | Aceptado |
| 28 | A×50 | A×499 | Aceptado |
| 29 | A×50 | A×500 | Aceptado |
| 30 | A×50 | A×501 | Rechazado |
| 31 | A×51 | null | Rechazado |
| 32 | A×51 | Vacío | Rechazado |
| 33 | A×51 | A | Rechazado |
| 34 | A×51 | A×499 | Rechazado |
| 35 | A×51 | A×500 | Rechazado |
| 36 | A×51 | A×501 | Rechazado |

**Consideraciones importantes:**

- A representa una cadena de un carácter.
- AB representa una cadena de dos caracteres.
- A×49 representa una cadena de 49 caracteres.
- A×50 representa una cadena de 50 caracteres.
- A×51 representa una cadena de 51 caracteres.
- A×499 representa una cadena de 499 caracteres.
- A×500 representa una cadena de 500 caracteres.
- A×501 representa una cadena de 501 caracteres.
- null debe enviarse como un valor nulo real cuando la interfaz y el mecanismo de automatización lo permitan.
- No confundir NULL con una cadena vacía.
- Para los escenarios rechazados, comprobar que la aplicación muestre el rechazo correspondiente y que no se registre la categoría.

**Importante sobre los datos:** Los nombres válidos deben ser únicos para evitar que una prueba falle por duplicidad en lugar de por la validación que realmente se desea comprobar. Se puede generar un identificador único para los nombres válidos, respetando siempre las longitudes máximas y mínimas.

Para los casos de nombre vacío y longitud inválida, utilizar exactamente los valores de entrada definidos.

---

## 6. Implementación de UPDATE — 36 casos Pairwise

Modificar el archivo:

`Features/Categoria/Update.feature`

Implementar nuevamente los 36 casos de la matriz Pairwise para la operación de actualización.

**Cada combinación debe ser un escenario independiente.**

Identificar los escenarios de esta manera:

- CAT-UPD-PW-01
- CAT-UPD-PW-02
- CAT-UPD-PW-03
- ...
- CAT-UPD-PW-36

Cada escenario debe:

1. Crear o preparar una categoría activa que pueda actualizarse.
2. Acceder a la interfaz de categorías.
3. Seleccionar la categoría correspondiente.
4. Abrir el formulario de actualización.
5. Introducir el nombre y la descripción de la combinación correspondiente.
6. Guardar los cambios.
7. Comprobar el resultado esperado.
8. Verificar los valores finales de la categoría.
9. Verificar que una actualización rechazada no modifique los datos originales.
10. Limpiar los datos de prueba cuando corresponda.

### 6.1. Matriz Pairwise para UPDATE

Utilizar exactamente las mismas 36 combinaciones y resultados definidos en la sección 5.1.

Los valores de entrada deben conservarse sin modificaciones.

La diferencia está en la operación ejecutada: en lugar de registrar una categoría nueva, se debe actualizar una categoría existente.

### 6.2. Consideraciones adicionales de UPDATE

- La categoría que se actualizará debe existir previamente y estar activa.
- Los escenarios deben tener datos independientes para evitar interferencias.
- Una actualización válida debe conservar el identificador original de la categoría.
- Una actualización inválida no debe modificar el registro.
- Para los casos aceptados, comprobar que los nuevos valores se hayan persistido.
- Para los casos rechazados, comprobar que se mantengan los valores anteriores.
- La validación de nombre duplicado debe respetar las reglas reales de la aplicación.
- No utilizar un nombre que ya exista en otra categoría activa, salvo que el escenario esté diseñado específicamente para comprobar duplicidad.

**Importante:** Al actualizar una categoría, no debe considerarse duplicado su propio nombre original. Verificar que el sistema permita conservar el mismo nombre cuando corresponda.

---

## 7. Implementación de Gherkin y Step Definitions

Implementar los pasos necesarios para los escenarios de INSERT y UPDATE.

Archivo de referencia:

`StepDefinitions/CategoriaSteps.cs`

Si el proyecto utiliza una organización diferente para los Step Definitions, respetarla.

Los pasos deben estar escritos utilizando Given, When y Then, siguiendo el estilo de los escenarios existentes.

Se recomienda reutilizar pasos para:

- Preparar una categoría.
- Acceder a la administración de categorías.
- Abrir el formulario de registro.
- Abrir el formulario de actualización.
- Introducir el nombre.
- Introducir la descripción.
- Guardar la categoría.
- Actualizar la categoría.
- Comprobar el resultado de la operación.
- Verificar los mensajes de validación.
- Comprobar que el registro exista.
- Comprobar que el registro no exista.
- Verificar que los valores originales permanezcan intactos.

No crear un Step Definition diferente para cada combinación si los pasos pueden reutilizarse.

Los valores específicos deben proporcionarse desde los escenarios Gherkin.

Utilizar Scenario Outline y Examples cuando sean compatibles con la implementación existente. Si se utilizan, garantizar que cada fila de Examples se ejecute y reporte como un caso de prueba independiente.

No utilizar pruebas unitarias ni pruebas de integración directa con servicios para sustituir las pruebas UI Based.

---

## 8. Page Object Model (POM)

Todas las pruebas deben respetar el patrón Page Object Model implementado actualmente.

Revisar los Page Objects existentes y reutilizar sus mecanismos.

Si ya existe un Page Object para Categoría, utilizarlo y ampliarlo cuando sea necesario.

Si no existe, crearlo siguiendo exactamente las convenciones del proyecto.

Las interacciones con la interfaz deben estar encapsuladas en los Page Objects.

Evitar colocar selectores, localizadores y lógica de interacción directamente dentro de los Step Definitions.

Los Page Objects deben encargarse de las operaciones correspondientes al formulario de registro y actualización, así como de las verificaciones necesarias.

No modificar la arquitectura general del proyecto.

---

## 9. SELECT y DELETE — No modificar

Los siguientes archivos deben permanecer exactamente como están:

- `Features/Categoria/Select.feature`
- `Features/Categoria/Delete.feature`

Tampoco modificar los Step Definitions, Page Objects ni configuraciones que actualmente permiten ejecutar correctamente estas pruebas.

Los escenarios de SELECT y DELETE ya están definidos y deben conservarse.

Únicamente se permite realizar cambios si existe un problema técnico que impida ejecutar las nuevas pruebas y se demuestra que la corrección es indispensable. En ese caso, documentar el motivo y limitar el cambio estrictamente a lo necesario.

No agregar nuevos escenarios de SELECT ni DELETE.

---

## 10. No modificar las pruebas de Autor ni del proceso principal

Las pruebas existentes de las siguientes funcionalidades deben mantenerse sin cambios:

- CRUD de Autor.
- Proceso principal de préstamo, devolución y multa.
- Cualquier otro escenario que ya se encuentre implementado.

Autor debe utilizarse como referencia para implementar Categoría, no como una funcionalidad que deba modificarse.

No alterar sus escenarios, resultados, configuraciones ni comportamiento.

---

## 11. Ejecución y validación de las pruebas

Una vez implementados los escenarios, ejecutar las pruebas y verificar su funcionamiento real.

### 11.1. Validaciones obligatorias

Comprobar que:

- El proyecto compile correctamente.
- Los archivos `.feature` sean reconocidos.
- Los Step Definitions estén vinculados correctamente.
- Los Page Objects funcionen.
- Los 36 escenarios de INSERT se ejecuten.
- Los 36 escenarios de UPDATE se ejecuten.
- Los escenarios de SELECT sigan funcionando.
- Los escenarios de DELETE sigan funcionando.
- Las pruebas de Autor continúen funcionando.
- Las pruebas del proceso principal continúen funcionando.
- No existan dependencias entre escenarios.
- No queden datos de prueba que provoquen fallos en ejecuciones posteriores.

### 11.2. Resultados esperados

La implementación debe contemplar:

| Operación | Cantidad de escenarios |
|---|---:|
| INSERT | 36 |
| UPDATE | 36 |
| DELETE | Los existentes, sin cambios |
| SELECT | Los existentes, sin cambios |
| **Total nuevo de Categoría** | **72 escenarios Pairwise + escenarios existentes de DELETE y SELECT** |

Cada combinación debe aparecer en el reporte de ejecución con su código identificador.

### 11.3. Ejecución repetida

Ejecutar las pruebas al menos dos veces para comprobar que:

- Los datos se preparan correctamente.
- Los escenarios no dependen de ejecuciones anteriores.
- No aparecen errores por duplicidad de registros.
- La limpieza de datos funciona.
- Los resultados son consistentes.

No considerar terminada la tarea únicamente porque el proyecto compile.

Las pruebas deben ejecutarse realmente en la interfaz de usuario.

Si alguna prueba no puede ejecutarse por problemas del entorno, documentarlo claramente y no reportarla como exitosa.

---

## 12. Restricciones importantes

1. No desarrollar nuevas funcionalidades del sistema.
2. No modificar la lógica de negocio del sistema para hacer pasar las pruebas.
3. No modificar el CRUD de Autor.
4. No modificar el proceso principal.
5. No modificar los escenarios existentes de SELECT y DELETE de Categoría.
6. No reemplazar las pruebas UI Based por pruebas directas de API o base de datos.
7. No omitir ninguna de las 36 combinaciones de Pairwise.
8. No agrupar varias combinaciones en una única ejecución que impida identificar individualmente sus resultados.
9. No crear una arquitectura diferente a la existente.
10. No duplicar innecesariamente Page Objects ni Step Definitions.
11. No introducir dependencias nuevas sin comprobar antes si el proyecto ya dispone de ellas.
12. No modificar archivos ajenos a esta tarea.
13. Mantener las convenciones de nombres y estilo de código existentes.
14. No alterar las configuraciones actuales de ejecución salvo que sea indispensable.

---

## 13. Entregables finales

Al terminar, proporcionar:

### A. Archivos implementados

Indicar los archivos creados y modificados, explicando brevemente su propósito.

### B. Escenarios implementados

Presentar un resumen de:

- Los 36 escenarios de INSERT.
- Los 36 escenarios de UPDATE.
- Los escenarios existentes de SELECT y DELETE que se conservaron.

### C. Arquitectura POM

Explicar cómo se utilizaron los Page Objects y cómo se conectan con los Step Definitions y los Features.

### D. Resultados de ejecución

Presentar una tabla con:

| Operación | Total | Exitosas | Fallidas | No ejecutadas |
|---|---:|---:|---:|---:|
| INSERT | 36 | | | |
| UPDATE | 36 | | | |
| SELECT | Existentes | | | |
| DELETE | Existentes | | | |

Los resultados deben corresponder a ejecuciones reales.

### E. Problemas encontrados

Documentar cualquier inconveniente detectado en:

- Formularios.
- Validaciones.
- Interacción con la interfaz.
- Page Objects.
- Step Definitions.
- Configuración de pruebas.
- Persistencia de datos.

No corregir funcionalidades del sistema fuera del alcance de esta tarea.

### F. Resumen final

Indicar si se completaron todos los escenarios, si las pruebas se ejecutaron correctamente y si se conservó la funcionalidad anterior.

---

## 14. Criterio de aceptación final

La tarea se considerará terminada únicamente cuando:

- [ ] Se haya analizado detalladamente la estructura existente.
- [ ] Se haya revisado el CRUD de Autor como referencia.
- [ ] Se hayan implementado los 36 escenarios Pairwise de INSERT.
- [ ] Se hayan implementado los 36 escenarios Pairwise de UPDATE.
- [ ] Cada combinación tenga un escenario identificable e independiente.
- [ ] Las pruebas utilicen BDD + Gherkin.
- [ ] Las pruebas utilicen Page Object Model.
- [ ] Las pruebas sean UI Based y ejecuten las operaciones desde la interfaz.
- [ ] Se comprueben tanto los resultados aceptados como los rechazados.
- [ ] SELECT y DELETE permanezcan sin modificaciones.
- [ ] Autor permanezca sin modificaciones.
- [ ] El proceso principal permanezca sin modificaciones.
- [ ] El proyecto compile y las pruebas se ejecuten correctamente.
- [ ] Se hayan comprobado ejecuciones repetidas.
- [ ] Se entregue el resumen de implementación y resultados reales.

**Prioridad principal:** Implementar correctamente los 72 escenarios Pairwise de Categoría (36 INSERT y 36 UPDATE), siguiendo la misma arquitectura y metodología que ya utiliza el proyecto, sin afectar ninguna funcionalidad o prueba existente.