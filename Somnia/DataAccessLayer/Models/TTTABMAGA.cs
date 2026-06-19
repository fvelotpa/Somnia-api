using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codmaga", "codditt")]
[Table("TTTABMAGA")]
[Index("tb_desmaga", Name = "TTTABMAGA_i267_1")]
public partial class TTTABMAGA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Magazzino
    /// </summary>
    [Key]
    public short tb_codmaga { get; set; }

    /// <summary>
    /// Descrizione Magazzino
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desmaga { get; set; }

    /// <summary>
    /// Tipo mag. Blank=propria, C=altrui, F=pr.pr.terzi, X=altrui presso terzi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flclavo { get; set; } = null!;

    /// <summary>
    /// Codice Clienti/Fornitore (Conto lavorazione)
    /// </summary>
    public int tb_magconto { get; set; }

    /// <summary>
    /// Data ultimo agg. registro conto lavoro
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datacs { get; set; }

    /// <summary>
    /// Progressivo ultimo agg. registro conto lavoro
    /// </summary>
    public int tb_progr { get; set; }

    /// <summary>
    /// Applica pol. basate su scorta minima
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_appscmin { get; set; } = null!;

    /// <summary>
    /// Considera MRP
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_consmrp { get; set; } = null!;

    /// <summary>
    /// Codice magazzino assimilato
    /// </summary>
    public short tb_magass { get; set; }

    /// <summary>
    /// Gestione conto lavoro (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gescl { get; set; } = null!;

    /// <summary>
    /// Codice destinazione (non usato)
    /// </summary>
    public int tb_coddest { get; set; }

    /// <summary>
    /// Applica pol. basate su fabbisogno a lotti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_applotti { get; set; } = null!;

    /// <summary>
    /// rag. soc. conto associato
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descr1 { get; set; }

    /// <summary>
    /// descr. magazzino assimilato
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmagas { get; set; }

    /// <summary>
    /// descr. destinazione associata
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desdestin { get; set; }
}
