using System;
using System.Collections.Generic;
using System.Text;

/* 
 * each piece needs:
 * position *couple option: int[], tuple, custom Postition class object. lwk think class is easiest and i can have methods to convert int to chess coord so like (0,1) to a2 yo how do i turn on line wrapping come back - ik now*
 * ok i think for this ^ im going to go with a class bc everything else has a class it also (maybe) makes code +readable to see smth return type Position then int[] iykwim
 * 
 * type (could maybe be a subclass setup of piece and use polymorphism for a move method? or just a string idk which is better practice...) *idk depends*
 * aha i made Pieces/ and that has the subclasses and its looks nice and organised and i can do cool polymorphism too
 * ok enums exist im combining the ideas
 * 
 * value - attached to type in some way wtv that means ill figure it out (maybe this would be in game.cs ill see)
 * ^ this is going in the subclasses all day (and in here i think i need to do that idk if subclasses can have properties that the superclass doesnt - will google)
 * 
 * side/colour *string/bool and like true = white or smth and then call it White or smth - whichever is lower runtime and memory ill google that when i write this*
 * 
 */

namespace Chess.ChessLogic.Pieces
{
    internal class Piece
    {
        
    }
}
