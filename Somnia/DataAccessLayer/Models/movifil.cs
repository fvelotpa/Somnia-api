using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("mo_codifil", "mo_child", "mo_form", "mo_control", "mo_colkeyname", "mo_colkeyvalue", "mo_colvalue")]
[Table("movifil")]
[Index("mo_codifil", Name = "movifil_mo_codifil")]
public partial class movifil
{
    /// <summary>
    /// Cod. impostazione
    /// </summary>
    [Key]
    public short mo_codifil { get; set; }

    /// <summary>
    /// child a cui è agganciata l&apos;impostazione (es: bnmgshce)
    /// </summary>
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string mo_child { get; set; } = null!;

    /// <summary>
    /// nome della form contenitrice del controllo (es: frmmgsche)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string mo_form { get; set; } = null!;

    /// <summary>
    /// nome controllo (per le colonne di griglia --&gt; la griglia)
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string mo_control { get; set; } = null!;

    /// <summary>
    /// nel caso in cui il controllo sia una griglia, il nome della colonna chiave contenente la proprietà a cui applicare il valore
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string mo_colkeyname { get; set; } = null!;

    /// <summary>
    /// nel caso in cui il controllo sia una griglia, il valore della colonna indicata in mo_colkeyname a cui applicare il valore
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string mo_colkeyvalue { get; set; } = null!;

    /// <summary>
    /// nel caso in cui il controllo sia una griglia, il nome della colonna in cui applicare mo_valore
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string mo_colvalue { get; set; } = null!;

    /// <summary>
    /// valore da proporre
    /// </summary>
    [Unicode(false)]
    public string? mo_valore { get; set; }

    /// <summary>
    /// controllo bloccatto S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mo_locked { get; set; } = null!;

    /// <summary>
    /// Numero progressivo che indica con quale ordine devono essere elaborate le righe
    /// </summary>
    public short? mo_ordin { get; set; }
}
