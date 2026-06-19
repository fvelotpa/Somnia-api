using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Chiusure periodiche cons. su  preventivi/rev/var
/// </summary>
[PrimaryKey("cch_commeca", "cch_prevnum", "cch_prevrev", "cch_varid", "cch_datchiu", "codditt")]
[Table("comchiu")]
public partial class comchiu
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Num commessa
    /// </summary>
    [Key]
    public int cch_commeca { get; set; }

    /// <summary>
    /// Num preventivo comm.
    /// </summary>
    [Key]
    public int cch_prevnum { get; set; }

    /// <summary>
    /// Num revisione preventivo
    /// </summary>
    [Key]
    public short cch_prevrev { get; set; }

    /// <summary>
    /// id. variante
    /// </summary>
    [Key]
    public short cch_varid { get; set; }

    /// <summary>
    /// data della chiusura
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime cch_datchiu { get; set; }

    /// <summary>
    /// data effettuaz. dell&apos;operazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cch_ultagg { get; set; }

    /// <summary>
    /// somma dei costi effettivi alla data
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cch_actcost { get; set; }

    /// <summary>
    /// somma dei costi a finire alla data
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cch_remcost { get; set; }

    /// <summary>
    /// Costo totale preventivato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cch_costotot { get; set; }

    /// <summary>
    /// Prezzo concordato
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal cch_przconc { get; set; }

    /// <summary>
    /// nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? cch_opnome { get; set; }

    /// <summary>
    /// somma delle diff di costo alla data
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cch_diffcost { get; set; }

    /// <summary>
    /// costi programmati totali alla data
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cch_totcost { get; set; }

    /// <summary>
    /// somma delle diff di costo totale (ordini e effettivi)  alla data
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cch_totdiffcost { get; set; }

    [ForeignKey("cch_commeca, cch_prevnum, cch_prevrev, cch_varid, codditt")]
    [InverseProperty("comchius")]
    public virtual prevent prevent { get; set; } = null!;
}
