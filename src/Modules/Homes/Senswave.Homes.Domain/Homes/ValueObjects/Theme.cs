using Senswave.Abstractions.ValueObjects;


/*
 Value objects that stores all themes available for user
 User may chose one of this themes while creating / editing home view
 FOR NOW IT IS NOT INJECTED IN THE HOME MODEL
 */
public enum Theme
{
    // TODO: Discuss With frontend about possible themes
    // While frontend develop new styles you may add title of each Theme here (for example: dark, light)
    
    Dark,
    Light
}