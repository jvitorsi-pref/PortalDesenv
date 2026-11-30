function mostrarLoading() {
    console.log("Mostrou loading"); // Verifica se a função está sendo chamada
    document.getElementById('loading').style.display = 'block';
}

function esconderLoading() {
    document.getElementById('loading').style.display = 'none';
    console.log("Ocultou loading"); // Verifica se a função está sendo chamada
}