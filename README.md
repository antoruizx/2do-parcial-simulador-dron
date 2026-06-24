# Simulador de Trayectoria de Dron – Parcial Programación III

Este proyecto implementa el sistema de navegación de un dron utilizando:
- Recursión
- Backtracking
- Heurística de menor grado (Warnsdorff)
- Persistencia con ADO.NET (Npgsql)
- PostgreSQL
- Configuración externa con `appsettings.json`

El dron se mueve con el patrón 2x1 (movimiento de caballo) y debe recorrer todas las parcelas alcanzables desde su punto de despegue sin repetir ninguna.

---

## 🧩 Características principales

### ✔ Algoritmo de vuelo (DroneSolver)
- Movimiento 2x1 exacto (8 posibles destinos).
- Recursión + backtracking.
- Ordenamiento por menor grado (heurística obligatoria).
- Conteo previo de parcelas alcanzables.
- Retorno `false` si no existe solución.

### ✔ Persistencia (PersistenceService)
- Uso estricto de ADO.NET síncrono con Npgsql.
- Transacción completa (BEGIN / COMMIT / ROLLBACK).
- Inserción del master con `RETURNING id`.
- Inserción del detalle con `while` (sin for/foreach).
- Ofuscación:
  - Paso par → multiplicado por 2.
  - Paso impar → negativo.
- Lectura de los últimos 5 registros con `ExecuteReader`.
- Reconstrucción inversa de los pasos.

### ✔ Interfaz de consola
- Lectura del enunciado desde `enunciado.txt`.
- Validación de N y coordenadas.
- Impresión de la matriz final (con `.` para no alcanzables).
- Mensajes claros de éxito o sin solución.
- Reporte final de los últimos 5 pasos reconstruidos.

---

## 🗄 Base de datos

Tablas requeridas:

```sql
CREATE TABLE tb_master_control (
    id SERIAL PRIMARY KEY,
    fecha_ejecucion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    tamano_terreno INT NOT NULL,
    coordenada_x INT NOT NULL,
    coordenada_y INT NOT NULL
);

CREATE TABLE tb_det_log (
    id SERIAL PRIMARY KEY,
    id_master INT NOT NULL,
    paso INT NOT NULL,
    coordenada_x INT NOT NULL,
    coordenada_y INT NOT NULL,
    CONSTRAINT fk_master
        FOREIGN KEY (id_master)
        REFERENCES tb_master_control(id)
        ON DELETE CASCADE
);
