using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface Subject
{
    public void subscribeObserver(Observer observer);
    public void unSubscribeObserver(Observer observer);
    public void notifyObserver();
    public string subjectDetails();
}
