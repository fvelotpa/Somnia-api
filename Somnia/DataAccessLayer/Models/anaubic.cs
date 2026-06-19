using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica delle ubicazioni
/// </summary>
[PrimaryKey("au_ubicaz", "au_magaz", "codditt")]
[Table("anaubic")]
[Index("codditt", Name = "anaubic_KEYTER")]
[Index("au_magaz", "au_ubicaz", Name = "anaubic_i245_98")]
public partial class anaubic
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id ubicazione
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string au_ubicaz { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino (sempre diverso da  zero..)
    /// </summary>
    [Key]
    public short au_magaz { get; set; }

    /// <summary>
    /// zona
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_zona { get; set; } = null!;

    /// <summary>
    /// scaffale-corsia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_scaff { get; set; } = null!;

    /// <summary>
    /// Posizione (= montante)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string au_posiz { get; set; } = null!;

    /// <summary>
    /// Piano
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string au_piano { get; set; } = null!;

    /// <summary>
    /// cella
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string au_cella { get; set; } = null!;

    /// <summary>
    /// Tipo ubicazione : S= stock P=picking A= altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_tipo { get; set; } = null!;

    /// <summary>
    /// Indica l&apos;ordine delle ubicazioni nel calcolo del percorso per il picking
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal au_percorso { get; set; }

    /// <summary>
    /// Ind. rotazione (esprime la comodità di accesso)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal au_indrot { get; set; }

    /// <summary>
    /// Volume in dm3/lt
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal au_volume { get; set; }

    /// <summary>
    /// ubicaz. monoprodotto S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_monopr { get; set; } = null!;

    /// <summary>
    /// lievllo 1=zona 2 = scaffale 3 = posizione 4=piano 5=cella
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_livello { get; set; } = null!;

    /// <summary>
    /// id barcode &apos;99&apos; + progressivo numerico di 7 char , rimepito di zeri a sinistra (tot 9 char) -&gt; 2/5 interl o datamatrix
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string au_barcode { get; set; } = null!;

    /// <summary>
    /// ubicaz. boccata  S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string au_bloccata { get; set; } = null!;

    /// <summary>
    /// Descrizione ubicazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? au_descr { get; set; }
}
