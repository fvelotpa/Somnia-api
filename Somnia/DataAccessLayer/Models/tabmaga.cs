using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Magazzini/depositi/terzisti
/// </summary>
[PrimaryKey("tb_codmaga", "codditt")]
[Table("tabmaga")]
[Index("tb_desmaga", Name = "tabmaga_i267_1")]
public partial class tabmaga
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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
    /// Applica pol. basate su fabbisogno a lotti &apos; fin qui rel 14
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_applotti { get; set; } = null!;

    /// <summary>
    /// cod. stabilimento
    /// </summary>
    public int tb_codstab { get; set; }

    /// <summary>
    /// Gest. ubicaz. dinamiche
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestubi { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica di default se non gestite le ubicaz. dinamiche
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tb_dubicaz { get; set; } = null!;

    /// <summary>
    /// Gest. matricole
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestmat { get; set; } = null!;

    /// <summary>
    /// num matricola di default se non gestite le matricole
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string tb_dmatric { get; set; } = null!;

    /// <summary>
    /// Gest. lotti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestlot { get; set; } = null!;

    /// <summary>
    /// num. lotto di default se non gestiti lotti (OBSOLETO. da net 2012 sostituito con tb_dlottox)
    /// </summary>
    public int tb_dlotto { get; set; }

    /// <summary>
    /// ubic. dinamica di default stock
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tb_dubicst { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica di default produzione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tb_dubicpr { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica di default ricevimento
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tb_dubicri { get; set; } = null!;

    /// <summary>
    /// ubic. dinamica di default uscita
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string tb_dubicus { get; set; } = null!;

    /// <summary>
    /// cod. lotto di default se non gestiti lotti
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_dlottox { get; set; }

    /// <summary>
    /// Visibile da modulo collegamento e-commerce (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_webvis { get; set; } = null!;

    /// <summary>
    /// Magazzino drop shipping
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dropship { get; set; } = null!;

    /// <summary>
    /// Gestione conto lavoro passivo da impegni di produzione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestipcl { get; set; } = null!;

    [InverseProperty("tabmaga")]
    public virtual ICollection<artdef> artdefs { get; set; } = new List<artdef>();

    [InverseProperty("tabmaga")]
    public virtual ICollection<artpro> artpros { get; set; } = new List<artpro>();

    [InverseProperty("tabmaga")]
    public virtual ICollection<keymag> keymags { get; set; } = new List<keymag>();

    [InverseProperty("tabmaga")]
    public virtual ICollection<keyord> keyords { get; set; } = new List<keyord>();
}
