// JavaScript del AD01. Los usuarios y la sesión siguen en el navegador como en el AD01
// (el login no se exige en el AD02); los mantenimientos ahora se guardan en SQL Server.

let colorEstado = {
  "Pendiente": "secondary",
  "En revisión": "info",
  "En proceso": "warning",
  "Finalizado": "success",
  "Cancelado": "danger"
};

let usuariosBase = [
  { nombre: "Adrian Alexander", correo: "admin@mecanica.com", contrasenia: "admin123", rol: "Administrador", habilitado: true },
  { nombre: "María López", correo: "maria@gmail.com", contrasenia: "maria123", rol: "Cliente", habilitado: true },
  { nombre: "Pedro Gomez", correo: "pedro@correo.com", contrasenia: "pedro123", rol: "Cliente", habilitado: false }
];

// leer lo que esta guardado en el navegador
let usuarios = JSON.parse(localStorage.getItem("usuarios"));
if (usuarios == null) {
  usuarios = usuariosBase;
}

let sesion = JSON.parse(sessionStorage.getItem("sesion"));

guardar();


// FUNCIONES

// guarda los usuarios (las solicitudes ya no: van a la base de datos)
function guardar() {
  localStorage.setItem("usuarios", JSON.stringify(usuarios));
}


function fechaHoy() {
  let hoy = new Date();
  let anio = hoy.getFullYear();
  let mes = hoy.getMonth() + 1;
  let dia = hoy.getDate();

  if (mes < 10) {
    mes = "0" + mes;
  }
  if (dia < 10) {
    dia = "0" + dia;
  }

  return anio + "-" + mes + "-" + dia;
}

// mensaje para que inicie sesion
function pedirLogin() {
  Swal.fire({
    title: "Inicie sesión",
    text: "Debe iniciar sesión",
    icon: "info",
    confirmButtonText: "Ir a Iniciar Sesión",
    allowOutsideClick: false
  }).then(function () {
    window.location.href = "/Home/Login";
  });
}


// MENU

// si hay sesion el boton dice "Cerrar Sesion"
let botonLogin = document.querySelector(".boton-login");

if (sesion != null) {
  botonLogin.textContent = "Cerrar Sesion";

  botonLogin.addEventListener("click", function (e) {
    e.preventDefault();
    sessionStorage.removeItem("sesion");
    window.location.href = "/Home/Login";
  });
}

// solo el administrador puede entrar a Administracion
let enlaceAdmin = document.getElementById("enlace-admin");

enlaceAdmin.addEventListener("click", function (e) {
  if (sesion == null) {
    e.preventDefault();
    pedirLogin();
  } else if (sesion.rol != "Administrador") {
    e.preventDefault();
    Swal.fire("Acceso denegado", "Solo el administrador puede entrar a Administración", "error");
  }
});

// para ver Mis Mantenimientos hay que iniciar sesion
let enlaceMis = document.getElementById("enlace-mis");

enlaceMis.addEventListener("click", function (e) {
  if (sesion == null) {
    e.preventDefault();
    pedirLogin();
  }
});


// LOGIN

let formLogin = document.getElementById("formulario");

if (formLogin != null) {
  formLogin.addEventListener("submit", function (e) {
    e.preventDefault();

    let correo = document.getElementById("correo").value.trim().toLowerCase();
    let clave = document.getElementById("contrasenia").value;

    // buscar el usuario con ese correo y contraseña
    let usuario = usuarios.find(function (u) {
      return u.correo == correo && u.contrasenia == clave;
    });

    if (usuario == undefined) {
      Swal.fire("Error", "Correo o contraseña incorrectos", "error");
    } else if (usuario.habilitado == false) {
      Swal.fire("Cuenta deshabilitada", "Contacte al administrador", "warning");
    } else {
      // guardar la sesion
      sesion = { nombre: usuario.nombre, correo: usuario.correo, rol: usuario.rol };
      sessionStorage.setItem("sesion", JSON.stringify(sesion));

      Swal.fire("Bienvenido", usuario.nombre, "success").then(function () {
        if (usuario.rol == "Administrador") {
          window.location.href = "/Mantenimientos";
        } else {
          window.location.href = "/Mantenimientos/MisMantenimientos";
        }
      });
    }
  });
}


// FORMULARIO DE SOLICITUD

let formCita = document.getElementById("formulario-cita");

if (formCita != null) {

  // no dejar escoger fechas pasadas al registrar (el servidor tambien lo valida)
  if (formCita.dataset.nuevo == "true") {
    document.getElementById("Fecha").min = fechaHoy();
  }

  // el cliente solo pide para el mismo, entonces se ponen sus datos
  if (sesion != null && sesion.rol == "Cliente" && formCita.dataset.nuevo == "true") {
    document.getElementById("ClienteNombre").value = sesion.nombre;
    document.getElementById("ClienteCorreo").value = sesion.correo;
    document.getElementById("ClienteNombre").readOnly = true;
    document.getElementById("ClienteCorreo").readOnly = true;
  }

  // al elegir la placa se muestran marca, modelo y año del vehiculo (vienen de la BD)
  let comboPlaca = document.getElementById("IdVehiculo");

  function mostrarVehiculo() {
    let opcion = comboPlaca.options[comboPlaca.selectedIndex];
    document.getElementById("marca").value = opcion.dataset.marca || "";
    document.getElementById("modelo").value = opcion.dataset.modelo || "";
    document.getElementById("anio").value = opcion.dataset.anio || "";
  }

  comboPlaca.addEventListener("change", mostrarVehiculo);
  mostrarVehiculo();
}


// ADMINISTRACION

let panelAdmin = document.getElementById("panel-admin");
let tablaUsuarios = document.getElementById("tabla-usuarios");

if (panelAdmin != null) {
  if (sesion == null) {
    pedirLogin();
  } else if (sesion.rol != "Administrador") {
    Swal.fire({
      title: "Acceso denegado",
      text: "Solo el administrador puede ver este contenido",
      icon: "error",
      allowOutsideClick: false
    }).then(function () {
      window.location.href = "/";
    });
  } else {
    // es el administrador: se muestra el panel
    panelAdmin.style.display = "block";
    mostrarUsuarios();
  }
}

// dibuja la tabla de usuarios
function mostrarUsuarios() {
  tablaUsuarios.innerHTML = "";

  usuarios.forEach(function (u) {
    let claseRol = "cliente";
    if (u.rol == "Administrador") {
      claseRol = "admin";
    }

    let claseEstado = "rojo";
    let textoEstado = "Deshabilitado";
    let textoBoton = "Habilitar";
    if (u.habilitado) {
      claseEstado = "verde";
      textoEstado = "Habilitado";
      textoBoton = "Deshabilitar";
    }

    let accion = "";
    if (u.rol == "Administrador") {
      accion = "Sesión activa";
    } else {
      accion = `<button class="btn btn-sm btn-secondary" onclick="cambiarUsuario('${u.correo}')">${textoBoton}</button>`;
    }

    tablaUsuarios.innerHTML += `
      <tr>
        <td><b>${u.nombre}</b></td>
        <td>${u.correo}</td>
        <td><span class="badge etiqueta ${claseRol}">${u.rol}</span></td>
        <td><span class="badge etiqueta ${claseEstado}">${textoEstado}</span></td>
        <td>${accion}</td>
      </tr>
    `;
  });
}

// habilitar o deshabilitar un usuario
function cambiarUsuario(correo) {
  let u = usuarios.find(function (x) {
    return x.correo == correo;
  });

  if (u.habilitado) {
    u.habilitado = false;
  } else {
    u.habilitado = true;
  }

  guardar();
  mostrarUsuarios();
}


// PERFIL

let tablaMias = document.getElementById("tabla-mis-solicitudes");

if (tablaMias != null) {
  if (sesion == null) {
    pedirLogin();
  } else {
    // datos del perfil
    document.getElementById("perfil-nombre").textContent = sesion.nombre;
    document.getElementById("perfil-correo").textContent = sesion.correo;
    document.getElementById("perfil-rol").textContent = sesion.rol;

    // los mantenimientos del cliente se piden al servidor (SQL Server)
    fetch("/Mantenimientos/PorCliente?correo=" + encodeURIComponent(sesion.correo))
      .then(function (r) { return r.json(); })
      .then(function (mias) {
        document.getElementById("perfil-total").textContent = mias.length;

        if (mias.length == 0) {
          tablaMias.innerHTML = "<tr><td colspan='5'>Todavía no tiene solicitudes registradas.</td></tr>";
        }

        mias.forEach(function (s) {
          let fila = document.createElement("tr");
          [s.id, s.vehiculo, s.servicio, s.fecha + " " + s.hora].forEach(function (texto, i) {
            let celda = document.createElement("td");
            if (i == 0) {
              let b = document.createElement("b");
              b.textContent = texto;
              celda.appendChild(b);
            } else {
              celda.textContent = texto;
            }
            fila.appendChild(celda);
          });
          let celdaEstado = document.createElement("td");
          let etiqueta = document.createElement("span");
          etiqueta.className = "badge text-bg-" + (colorEstado[s.estado] || "secondary");
          etiqueta.textContent = s.estado;
          celdaEstado.appendChild(etiqueta);
          fila.appendChild(celdaEstado);
          tablaMias.appendChild(fila);
        });
      });
  }
}
