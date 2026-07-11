using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestObserver : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Subject subject = new CommentaryObject(new List<Observer>(), "Soccer Match [2014AUG34]");
        Observer observer = new SMSUser(subject, "Adam Warner [New York]");
        observer.subscribe();
        Observer observer1 = new SMSUser(subject, "Tim Ronney [London]");
        observer1.subscribe();
        Commentary cObject = (Commentary)subject;
        cObject.setDesc("Welcome to live Soccer match");
        cObject.setDesc("Current score 0-0");
        observer1.unSubscribe();
        cObject.setDesc("It's a goal!!");
        cObject.setDesc("Current score 1-0");
        Observer observer2 = new SMSUser(subject, "Marrie [Paris]");
        observer2.subscribe();
        cObject.setDesc("It's another goal!!");
        cObject.setDesc("Half-time score 2-0");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
