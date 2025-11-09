// Smoothly drop the piece and play a sound when it lands
window.Test = function (id) {
    const piece = document.getElementById(id);
    if (!piece) return;

    // Start slightly above and drop into place
    piece.style.transform = "translateY(-300px)";
    piece.style.transition = "transform 0.4s ease-in";
    requestAnimationFrame(() => {
        piece.style.transform = "translateY(0)";
    });

    // Optional: landing sound
    const audio = new Audio("../sfx/Piece.mp3");
    audio.volume = 0.5;
    audio.playbackRate = 0.9 + Math.random() * 0.2;
    audio.play();
};
