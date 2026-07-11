using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommentaryObject :  Subject, Commentary
{
    private readonly List<Observer> observers;
    private string desc;
    private readonly string subjectDetailss;
    public CommentaryObject(List<Observer> observers,string subjectDetails)
    {
        this.observers = observers;
        this.subjectDetailss = subjectDetails;
    }

    public void subscribeObserver(Observer observer)
    {
        observers.Add(observer);
    }

    public void unSubscribeObserver(Observer observer)
    {
        int index = observers.IndexOf(observer);
        observers.RemoveAt(index);
    }
    public void notifyObserver()
    {
        foreach(Observer ob in observers)
        {
            ob.update(desc);
        }
    }

    public void setDesc(string desc)
    {
        this.desc = desc;
        notifyObserver();
    }

    public string subjectDetails()
    {
        return subjectDetailss;
    }

}
