string? name = null;

//null coalescing 
string displayName = name ?? "Guest";

//null conditional
int? length = name?.Length;

//null coalescing assignment
name ??= "Default Name";

