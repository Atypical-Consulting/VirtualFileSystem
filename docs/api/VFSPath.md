#### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md 'VirtualFileSystem')
### [Atypical\.VirtualFileSystem\.Core](VirtualFileSystem.md#Atypical.VirtualFileSystem.Core 'Atypical\.VirtualFileSystem\.Core')

## VFSPath Class

Represents a file system entry \(file or directory\) in the virtual file system\.

```csharp
public abstract record VFSPath : System.IComparable, System.IEquatable<Atypical.VirtualFileSystem.Core.VFSPath>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → VFSPath

Derived  
↳ [VFSDirectoryPath](VFSDirectoryPath.md 'Atypical\.VirtualFileSystem\.Core\.VFSDirectoryPath')  
↳ [VFSFilePath](VFSFilePath.md 'Atypical\.VirtualFileSystem\.Core\.VFSFilePath')

Implements [System\.IComparable](https://learn.microsoft.com/en-us/dotnet/api/system.icomparable 'System\.IComparable'), [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[VFSPath](VFSPath.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [VFSPath\(string\)](VFSPath.VFSPath(string).md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.VFSPath\(string\)') | Creates a new instance of [VFSPath](VFSPath.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath')\. |

| Properties | |
| :--- | :--- |
| [Depth](VFSPath.Depth.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.Depth') | Gets the depth of the file system entry\. The root directory has a depth of 0\. The depth of a file is the depth of its parent directory plus one\. The depth of a directory is the depth of its parent directory plus one\. |
| [HasParent](VFSPath.HasParent.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.HasParent') | Indicates whether the path has a parent directory\. |
| [IsRoot](VFSPath.IsRoot.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.IsRoot') | Gets a value indicating whether the directory is the root directory\. |
| [Name](VFSPath.Name.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.Name') | Gets the name of the file system entry\. The name of the root directory is [ROOT\_PATH](VFS.ROOT_PATH.md 'Atypical\.VirtualFileSystem\.Core\.VFS\.ROOT\_PATH')\. The name of a file is the name of the file with its extension\. |
| [Parent](VFSPath.Parent.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.Parent') | Gets the path of the parent directory\. |
| [Value](VFSPath.Value.md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.Value') | Gets the path of the file system entry with the VFS prefix\. |

| Methods | |
| :--- | :--- |
| [CompareTo\(object\)](VFSPath.CompareTo(object).md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.CompareTo\(object\)') | Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object\. |
| [Equals\(VFSPath\)](VFSPath.Equals(VFSPath).md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.Equals\(Atypical\.VirtualFileSystem\.Core\.VFSPath\)') | Indicates whether the current object is equal to another object of the same type\. |
| [GetAbsoluteParentPath\(int\)](VFSPath.GetAbsoluteParentPath(int).md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.GetAbsoluteParentPath\(int\)') | Gets the absolute path of the parent directory with depth [depthFromRoot](VFSPath.GetAbsoluteParentPath(int).md#Atypical.VirtualFileSystem.Core.VFSPath.GetAbsoluteParentPath(int).depthFromRoot 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.GetAbsoluteParentPath\(int\)\.depthFromRoot')\. The root directory has a depth of 0\. The depth of a file is the depth of its parent directory plus one\. The depth of a directory is the depth of its parent directory plus one\. |
| [GetHashCode\(\)](VFSPath.GetHashCode().md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.GetHashCode\(\)') | Serves as the default hash function\. |
| [IsMatch\(Regex\)](VFSPath.IsMatch(Regex).md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.IsMatch\(System\.Text\.RegularExpressions\.Regex\)') | Indicates whether the specified regular expression finds a match in the path\. |
| [StartsWith\(string\)](VFSPath.StartsWith(string).md 'Atypical\.VirtualFileSystem\.Core\.VFSPath\.StartsWith\(string\)') | Determines whether the path starts with the specified path\. |
