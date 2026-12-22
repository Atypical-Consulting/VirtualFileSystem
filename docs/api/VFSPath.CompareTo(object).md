#### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md 'VirtualFileSystem')
### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md#Atypical.VirtualFileSystem.Core 'Atypical\.VirtualFileSystem\.Core').[VFSPath](VFSPath.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath')

## VFSPath\.CompareTo\(object\) Method

Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object\.

```csharp
public int CompareTo(object? obj);
```
#### Parameters

<a name='Atypical.VirtualFileSystem.Core.VFSPath.CompareTo(object).obj'></a>

`obj` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

An object to compare with this instance\.

Implements [CompareTo\(object\)](https://learn.microsoft.com/en-us/dotnet/api/system.icomparable.compareto#system-icomparable-compareto(system-object) 'System\.IComparable\.CompareTo\(System\.Object\)')

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
A value that indicates the relative order of the objects being compared\. The return value has these meanings:

 

|Value|
|-|
|This instance precedes [obj](VFSPath.CompareTo(object).md#Atypical.VirtualFileSystem.Core.VFSPath.CompareTo(object).obj 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.CompareTo\(object\)\.obj') in the sort order.|
|This instance occurs in the same position in the sort order as [obj](VFSPath.CompareTo(object).md#Atypical.VirtualFileSystem.Core.VFSPath.CompareTo(object).obj 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.CompareTo\(object\)\.obj').|
|This instance follows [obj](VFSPath.CompareTo(object).md#Atypical.VirtualFileSystem.Core.VFSPath.CompareTo(object).obj 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.CompareTo\(object\)\.obj') in the sort order.|

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
[obj](VFSPath.CompareTo(object).md#Atypical.VirtualFileSystem.Core.VFSPath.CompareTo(object).obj 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.CompareTo\(object\)\.obj') is not the same type as this instance\.