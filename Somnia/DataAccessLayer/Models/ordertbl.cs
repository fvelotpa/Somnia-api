using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ordertbl")]
[Index("ot_nometab", Name = "ordertbl_keysec")]
public partial class ordertbl
{
    [Key]
    public short ot_order { get; set; }

    /// <summary>
    /// Nome della tabella
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ot_nometab { get; set; }

    /// <summary>
    /// Descrzione tabella
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ot_descr { get; set; }

    /// <summary>
    /// id. istanza (per i temporanei)
    /// </summary>
    public int ot_instid { get; set; }

    /// <summary>
    /// prodotto (Business, Comune, ecc)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ot_sw { get; set; } = null!;

    /// <summary>
    /// Per ditta S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ot_perditta { get; set; } = null!;

    /// <summary>
    /// Temporaneo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ot_istmp { get; set; } = null!;

    /// <summary>
    /// Aggiorna in conv. archivi (S=Si cioè sempre in ogni distribuzione, N=No cioè mai, C=Chiedi in busconv)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ot_aggiorna { get; set; } = null!;
}
