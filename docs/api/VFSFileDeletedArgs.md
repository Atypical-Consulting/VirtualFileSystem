#### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md 'VirtualFileSystem')
### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md#Atypical.VirtualFileSystem.Core 'Atypical\.VirtualFileSystem\.Core')

## VFSFileDeletedArgs Class

Provides data for the FileDeleted event\.

```csharp
public sealed class VFSFileDeletedArgs : Atypical.VirtualFileSystem.Core.VFSEventArgs
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.EventArgs](https://learn.microsoft.com/en-us/dotnet/api/system.eventargs 'System\.EventArgs') → [VFSEventArgs](VFSEventArgs.md 'Atypical\.VirtualFileSystem\.Core\.VFSEventArgs') → VFSFileDeletedArgs

| Constructors | |
| :--- | :--- |
| [VFSFileDeletedArgs\(VFSFilePath, string\)](VFSFileDeletedArgs.VFSFileDeletedArgs(VFSFilePath,string).md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.VFSFileDeletedArgs\(Atypical\.VirtualFileSystem\.Core\.VFSFilePath, string\)') | Initializes a new instance of the [VFSFileDeletedArgs](VFSFileDeletedArgs.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs') class\. |

| Properties | |
| :--- | :--- |
| [Content](VFSFileDeletedArgs.Content.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.Content') | Gets the content of the deleted file\. |
| [Message](VFSFileDeletedArgs.Message.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.Message') | Gets the message\. |
| [MessageTemplate](VFSFileDeletedArgs.MessageTemplate.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.MessageTemplate') | Gets the message template\. |
| [MessageWithMarkup](VFSFileDeletedArgs.MessageWithMarkup.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.MessageWithMarkup') | Gets the message with markup\. |
| [Path](VFSFileDeletedArgs.Path.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.Path') | Gets the path of the deleted file\. |
| [Timestamp](VFSFileDeletedArgs.Timestamp.md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.Timestamp') | Gets the timestamp when the file was deleted\. |

| Methods | |
| :--- | :--- |
| [ToString\(\)](VFSFileDeletedArgs.ToString().md 'Atypical\.VirtualFileSystem\.Core\.VFSFileDeletedArgs\.ToString\(\)') | Returns a string that represents the current object\. |
