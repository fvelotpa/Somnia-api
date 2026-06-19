using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazione organizzazione / aree di download (SS)
/// </summary>
[PrimaryKey("ado_tipoarea", "ado_adwprogr", "ado_ogprogr", "codditt")]
[Table("ssorgaree")]
public partial class ssorgaree
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// chiave : num progressivo dell&apos;area di download  o ftp (NB: se definito ad un livello, quelli sotto eredfitano virtualmente l&apos;accesso)
    /// </summary>
    [Key]
    public int ado_adwprogr { get; set; }

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione
    /// </summary>
    [Key]
    public int ado_ogprogr { get; set; }

    /// <summary>
    /// data iniz. autorizz. accesso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ado_datini { get; set; }

    /// <summary>
    /// data fine autorizz. accesso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ado_datfin { get; set; }

    /// <summary>
    /// Disattiva per quell&apos;utente (flag manutenibile dal partner via web)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ado_disattiva { get; set; } = null!;

    /// <summary>
    /// tipo di areaa a cui il file è associato D=area download;  F=ftp, ecc
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ado_tipoarea { get; set; } = null!;
}
