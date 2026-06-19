using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "amt_codart", "amt_fase", "amt_codmaga", "codditt")]
[Table("TTARTMATC")]
public partial class TTARTMATC
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string amt_codart { get; set; } = null!;

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short amt_codmaga { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm01 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm02 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm03 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm04 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm05 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm06 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm07 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm08 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm09 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm10 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm11 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm12 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm13 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm14 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm15 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm16 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm17 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm18 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm19 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm20 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm21 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm22 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm23 { get; set; }

    /// <summary>
    /// Scorta minima (quantita&apos;) 01 taglia
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sm24 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx01 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx02 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx03 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx04 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx05 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx06 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx07 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx08 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx09 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx10 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx11 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx12 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx13 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx14 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx15 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx16 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx17 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx18 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx19 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx20 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx21 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx22 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx23 { get; set; }

    /// <summary>
    /// Scota Massima (quantita&apos;) 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_sx24 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo01 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo02 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo03 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo04 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo05 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo06 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo07 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo08 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo09 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo10 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo11 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo12 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo13 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo14 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo15 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo16 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo17 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo18 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo19 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo20 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo21 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo22 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo23 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_mo24 { get; set; }

    /// <summary>
    /// scorta di sicurezza  01 (per ora non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss01 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss02 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss03 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss04 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss05 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss06 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss07 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss08 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss09 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss10 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss11 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss12 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss13 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss14 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss15 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss16 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss17 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss18 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss19 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss20 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss21 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss22 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss23 { get; set; }

    /// <summary>
    /// Lotto std di produzione o di riapprovigionamento 01
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal amt_ss24 { get; set; }

    /// <summary>
    /// Fase articolo
    /// </summary>
    [Key]
    public short amt_fase { get; set; }
}
