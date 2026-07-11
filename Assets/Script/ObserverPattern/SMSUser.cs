using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SMSUser : Observer
{
    private readonly Subject subject;
    private string desc;
    private string userInfor;
    public SMSUser(Subject subject, string userInfor)
    {
        this.subject = subject;
        this.userInfor = userInfor;
    }
    public void update(string desc)
    {
        this.desc = desc;
        display();
    }

    private void display()
    {
        Debug.Log("[" + userInfor + "]: " + desc);
    }

    public void subscribe()
    {
        Debug.Log("Subscribing " + userInfor + " to " + subject.subjectDetails() + "...");
        this.subject.subscribeObserver(this);
        Debug.Log("Subscribed successfully.");
    }

    public void unSubscribe()
    {
        Debug.Log("Unsubscribing " + userInfor + " to " + subject.subjectDetails() + "...");
        this.subject.unSubscribeObserver(this);
        Debug.Log("Unsubcribed successfully.");
    }

}
