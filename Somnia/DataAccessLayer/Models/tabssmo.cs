using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Moduli applicativi (SS) e bundle commerciali
/// </summary>
[PrimaryKey("tb_codsspr", "tb_codssmo", "codditt")]
[Table("tabssmo")]
public partial class tabssmo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prodotto
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string tb_codsspr { get; set; } = null!;

    /// <summary>
    /// cod. modulo (es: cog )
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssmo { get; set; } = null!;

    /// <summary>
    /// descr modulo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desssmo { get; set; } = null!;

    /// <summary>
    /// cod area applicativa a cui appartiene
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codssaa { get; set; } = null!;

    /// <summary>
    /// cod tecnico del modulo a 3 caratteri (es. 001 ) quello di actkey, busruila, ECC.
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codtecnico { get; set; } = null!;

    /// <summary>
    /// cod commerciale  (es. 02 ) (come da listino)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string tb_codcomm { get; set; } = null!;

    /// <summary>
    /// è un bundle? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_bundle { get; set; } = null!;

    /// <summary>
    /// sigla bundle (es. &apos;A&apos; opp &apos;B&apos;, ecc )
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_siglabundle { get; set; }

    /// <summary>
    /// tipo chiave filtro (es blank=tutti/BX/BE/WX/WE) (se blanck va sempre bene, se EX solo per chiavi excellence, ecc) (combo a 5 valori)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string tb_tipochiavef { get; set; } = null!;

    /// <summary>
    /// classe per assistenza/certificazione (B=base,S=sviluppo,X=mod nuovi,Y=specialistici,N=non definito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_classe { get; set; } = null!;
}
