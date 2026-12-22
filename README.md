# Orquestador de IA 
>**Nota:** Pruebas en C# luego actualizarte el ReadMe cuando ya pase a fase de preparacion plan par recordar porque estoy con varios proyectos a la ves:

## Plan:
- [x] Arquitectura Clean 👌
- [x] Reglas de negocio ya (estan en mi mente grabadas me da pereza ponerlas aqui por que son 5 retos cada uno con sus procesos
- [ ] Manejo de herramientas (tools): definir funciones locales en C# y detectar en la respuesta (TryGetProperty) cuando el modelo pide ejecutar una en lugar de responder texto.
- [ ] Seguridad: validar rutas y permisos antes de ejecutar cualquier accion sobre archivos locales.
- [ ] Streaming: activar stream = true para mostrar la respuesta conforme va llegando.
- [ ] Pasar de la app de consola a la interfaz de escritorio.
- [ ] Permitir control del computador modo Skydive (a futuro) no investigado ni documentado aun 

Repositorio de aprendizaje donde estoy construyendo desde cero un orquestador de IA en C# conectado a la API de Groq. La meta final es que pueda ejecutar funciones locales en mi computadora bajo reglas de seguridad.

## Que hace el proyecto actualmente

se conecta a un proveedores este caso  Groq con la autorizacion bearer , apikey  y luego manda un payload pidiendo un modelo , declaro yo quien lo manda user y el contenido que pregunta 
luego solo responde en un json crudo muestro tanto el json crudo en donde estan los tokens ,usage el proceso de pensamiento y mas cosas que me serviran para las reglas en domain

## Requisitos y configuracion

- .NET SDK instalado
- Ademas de  ```WINUI 3``` Instalado si no no compila 
- API key de Groq guardada como variable de entorno llamada `GROQ_API_KEY` luego probare con otros proveedores  NVIDEA NIM y mas  

Comando usado en Windows:
```powershell
setx GROQ_API_KEY "la_clave" 
```
>nota :aun se necesita sacar una api por cada user que clone mi repo y  que quiera usarla eso lo arreglo despues porque aun estoy probando y adaptandome 
