#### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md 'VirtualFileSystem')
### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md#Atypical.VirtualFileSystem.Core 'Atypical\.VirtualFileSystem\.Core')

## VFSFileRenamedArgs Class

Provides data for the FileRenamed event\.

```csharp
public sealed class VFSFileRenamedArgs : Atypical.VirtualFileSystem.Core.VFSEventArgs
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.EventArgs](https://learn.microsoft.com/en-us/dotnet/api/system.eventargs 'System\.EventArgs') → [VFSEventArgs](VFSEventArgs.md 'Atypical\.VirtualFileSystem\.Core\.VFSEventArgs') → VFSFileRenamedArgs

| Constructors | |
| :--- | :--- |
| [VFSFileRenamedArgs\(VFSFilePath, string, string, VFSFilePath\)](VFSFileRenamedArgs.VFSFileRenamedArgs(VFSFilePath,string,string,VFSFilePath).md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.VFSFileRenamedArgs\(Atypical\.VirtualFileSystem\.Core\.VFSFilePath, string, string, Atypical\.VirtualFileSystem\.Core\.VFSFilePath\)') | Initializes a new instance of the [VFSFileRenamedArgs](VFSFileRenamedArgs.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs') class\. |

| Properties | |
| :--- | :--- |
| [Message](VFSFileRenamedArgs.Message.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.Message') | Gets the message\. |
| [MessageTemplate](VFSFileRenamedArgs.MessageTemplate.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.MessageTemplate') | Gets the message template\. |
| [MessageWithMarkup](VFSFileRenamedArgs.MessageWithMarkup.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.MessageWithMarkup') | Gets the message with markup\. |
| [NewName](VFSFileRenamedArgs.NewName.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.NewName') | Gets the new name of the renamed file \(the file name only, not the full path\)\. |
| [NewPath](VFSFileRenamedArgs.NewPath.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.NewPath') | Gets the new path of the renamed file\. |
| [OldName](VFSFileRenamedArgs.OldName.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.OldName') | Gets the old name of the renamed file\. |
| [Path](VFSFileRenamedArgs.Path.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.Path') | Gets the source \(old\) path of the renamed file\. |
| [Timestamp](VFSFileRenamedArgs.Timestamp.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.Timestamp') | Gets the timestamp when the file was renamed\. |

| Methods | |
| :--- | :--- |
| [ToString\(\)](VFSFileRenamedArgs.ToString().md 'Atypical\.VirtualFileSystem\.Core\.VFSFileRenamedArgs\.ToString\(\)') | Returns a string that represents the current object\. |
