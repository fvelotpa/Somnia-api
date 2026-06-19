using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codledo", "tb_riga")]
[Table("tabledo")]
public partial class tabledo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice legame
    /// </summary>
    [Key]
    public int tb_codledo { get; set; }

    /// <summary>
    /// Numero riga per legame
    /// </summary>
    [Key]
    public int tb_riga { get; set; }

    /// <summary>
    /// Codice legame
    /// </summary>
    public int tb_codleva { get; set; }

    /// <summary>
    /// Tipo gestione - Offerte/Ordini/Doc. di magazzino
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_detipogest { get; set; } = null!;

    /// <summary>
    /// Tipo documento, se NULL - tutti i documenti per Nome tabella doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_detipork { get; set; } = null!;

    /// <summary>
    /// Nome tabella documento
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_denometab { get; set; } = null!;

    /// <summary>
    /// Serie doc., se NULL - tutte le serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_deserie { get; set; }

    /// <summary>
    /// Tipo B/F doc., se 0 - tutti Tipi B/F
    /// </summary>
    public int tb_detipobf { get; set; }

    /// <summary>
    /// Cod. conto conto, se 0 - tutti i conti
    /// </summary>
    public int tb_deconto { get; set; }

    /// <summary>
    /// Nome campo doc.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_denomecampo { get; set; } = null!;

    /// <summary>
    /// Tipo gestione - Offerte/Ordini/Doc. di magazzino
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_ortipogest { get; set; } = null!;

    /// <summary>
    /// Tipo documento, se NULL - tutti i documenti per Nome tabella doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ortipork { get; set; } = null!;

    /// <summary>
    /// Nome tabella documento
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_ornometab { get; set; } = null!;

    /// <summary>
    /// Serie doc., se NULL - tutte le serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_orserie { get; set; }

    /// <summary>
    /// Tipo B/F doc., se 0 - tutti Tipi B/F
    /// </summary>
    public int tb_ortipobf { get; set; }

    /// <summary>
    /// Cod. conto conto, se 0 - tutti i conti
    /// </summary>
    public int tb_orconto { get; set; }

    /// <summary>
    /// Nome campo doc.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_ornomecampo { get; set; } = null!;

    public short tb_istestata { get; set; }
}
