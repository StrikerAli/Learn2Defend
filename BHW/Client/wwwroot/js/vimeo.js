var vdo_play = "";

//function getWatchedTime(id) {
//    if (vdo_play) {
//        clearInterval(vdo_play);
//    }
//    var player = new Vimeo.Player(id);
//    var currentPos, percentage, vdoEndTym = "";
//    var time = player.getCurrentTime();

//    vdo_play = setInterval(function () {
//        player.on('timeupdate', function (getAll) {
//            currentPos = getAll.seconds; //get currentime
//            vdoEndTym = getAll.duration; //get video duration
//            percentage = (getAll.percent * 100) + "%";
//            console.log('currentPos: ' + currentPos);
//            console.log('percentage: ' + percentage);
//            console.log('vdoEndTym: ' + vdoEndTym);
//            document.getElementById('myInput').value = currentPos;
//        });
//        player.on('ended', function () {
//            clearInterval(vdo_play);
//        });
//    }, 1000);
//    return currentPos;
//}

//function getWatchedTime(videoId) {
//    return new Promise((resolve, reject) => {
//        const player = new Vimeo.Player(videoId);

//        player.getPlayed().then((played) => {
//            if (played.length > 0) {
//                const lastPlayedSegment = played[played.length - 1];
//                const watchedTime = lastPlayedSegment.end - lastPlayedSegment.start;
//                resolve(watchedTime);
//                document.getElementById('myInput').value = watchedTime;
//            } else {
//                resolve(0);
//            }
//        }).catch((error) => {
//            reject(error);
//        });
//    });
//}
function pauseVideo() {
    var player = new Vimeo.Player('vimeo-player'); // Replace 'vimeo-player' with your video player ID
    player.pause();
}
function test() {
    alert('hello');
}


function getWatchedTime(videoId) {
   
    return new Promise((resolve, reject) => {

        // Create a new Vimeo player instance
            const player = new Vimeo.Player(videoId);
        player.pause();
        player.getCurrentTime().then(function (seconds) {
            var currentTime = Math.round(seconds); 
            resolve(currentTime);
        }).catch(function (error) {
            
        });
      

    });
}

