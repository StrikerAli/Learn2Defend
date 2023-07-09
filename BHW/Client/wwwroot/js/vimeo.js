var vdo_play = "";
function pauseVideo() {
    var player = new Vimeo.Player('vimeo-player');
    player.pause();
}
function getWatchedTime(videoId) {
   
    return new Promise((resolve, reject) => {
            const player = new Vimeo.Player(videoId);
        player.pause();
        player.getCurrentTime().then(function (seconds) {
            var currentTime = Math.round(seconds); 
            resolve(currentTime);
        }).catch(function (error) {
            
        });
    });
}

