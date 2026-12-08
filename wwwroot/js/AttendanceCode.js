const form = document.getElementById("attendance-code-form");
const code1 = document.getElementById("code1");
const code2 = document.getElementById("code2");
const inputs = document.querySelectorAll(".otp-input")
var selection = 0;

console.dir(form);

code1.addEventListener("input",(e)=>{
    // console.dir(e);
    const target = e.target;


    if(target.nextElementSibling){
        
        target.nextElementSibling.focus();
    }
    else{
        code2.childNodes[1].focus();
    }
});
code2.addEventListener("input",(e)=>{
    // console.dir(e);
    const target = e.target;
    if(target.nextElementSibling){
        target.nextElementSibling.focus();
    }
});
 
code1.addEventListener("keydown",(e)=>{
    const target = e.target;
    if(e.key === "Backspace"){
        e.preventDefault();
        target.value = "";
        if(target.previousElementSibling){
            target.previousElementSibling.focus();
        }
    }
});
code2.addEventListener("keydown",(e)=>{
    const target = e.target;

    if(e.key === "Backspace"){
        e.preventDefault();
        target.value = "";
        if(target.previousElementSibling){
            target.previousElementSibling.focus();
        }
        else{
            code1.childNodes[5].focus();
        }
    }
});

