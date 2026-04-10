using Godot;
using Godot.Collections;
using System;

public interface IDataSave
{
    Dictionary ToDict();

    void FromDict(Dictionary dictionary);
}
