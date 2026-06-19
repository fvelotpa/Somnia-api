using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali Magazzino
/// </summary>
[Table("tabcaum")]
public partial class tabcaum
{
    /// <summary>
    /// Codice Causale
    /// </summary>
    [Key]
    public short tb_codcaum { get; set; }

    /// <summary>
    /// Descrizione Causale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descaum { get; set; }

    /// <summary>
    /// Tipo causale (c/to lav atti e pass):K=carico MP in c/l(att) E=reso lav a cli con tasf(att) F=reso non lav-lav senza trasf(att)  Y=scar MP per trasf a terz X=car MP da  trasf a terz P=car PF/SL da prod S=scar MP da c/lav V=car cto visione U=Scar cto vision
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipcaum { get; set; } = null!;

    /// <summary>
    /// Azione su Esistenza
    /// </summary>
    public short tb_esist { get; set; }

    /// <summary>
    /// Azione su Car. Fornitori
    /// </summary>
    public short tb_carfor { get; set; }

    /// <summary>
    /// Azione su Car. da produz.
    /// </summary>
    public short tb_carpro { get; set; }

    /// <summary>
    /// Azione su Car. vari
    /// </summary>
    public short tb_carvar { get; set; }

    /// <summary>
    /// Azione su Resi clienti
    /// </summary>
    public short tb_rescli { get; set; }

    /// <summary>
    /// Azione su Scar. Clienti
    /// </summary>
    public short tb_scacli { get; set; }

    /// <summary>
    /// Azione su Scar. a produz.
    /// </summary>
    public short tb_scapro { get; set; }

    /// <summary>
    /// Azione su Scar. vari
    /// </summary>
    public short tb_scavar { get; set; }

    /// <summary>
    /// Azione su Resi fornitori
    /// </summary>
    public short tb_resfor { get; set; }

    /// <summary>
    /// Azione su Giac. Iniziale
    /// </summary>
    public short tb_giaini { get; set; }

    /// <summary>
    /// Azione su Valore Car. Forn.
    /// </summary>
    public short tb_vcarfor { get; set; }

    /// <summary>
    /// Azione su Valore Car. produzione
    /// </summary>
    public short tb_vcarpro { get; set; }

    /// <summary>
    /// Azione su Valore Car. vari
    /// </summary>
    public short tb_vcarvar { get; set; }

    /// <summary>
    /// Azione su Valore resi clienti
    /// </summary>
    public short tb_vrescli { get; set; }

    /// <summary>
    /// Azione su Valore Scar. Clienti
    /// </summary>
    public short tb_vscacli { get; set; }

    /// <summary>
    /// Azione su Valore Acr. a produz.
    /// </summary>
    public short tb_vscapro { get; set; }

    /// <summary>
    /// Azione su Valore Scar. vari
    /// </summary>
    public short tb_vscavar { get; set; }

    /// <summary>
    /// Azione su Valore Resi Forn.
    /// </summary>
    public short tb_vresfor { get; set; }

    /// <summary>
    /// Azione su Valore Giac. Iniziale
    /// </summary>
    public short tb_vgiaini { get; set; }

    /// <summary>
    /// Azione su Ultimo Costo d&apos;acquisto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ultcos { get; set; } = null!;

    /// <summary>
    /// Azione su Ultimo prezzo di vendita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ultpre { get; set; } = null!;

    /// <summary>
    /// Azione su Data ultimo carico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dtulcar { get; set; } = null!;

    /// <summary>
    /// Azione su Data ultimo scarico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dtulsca { get; set; } = null!;

    /// <summary>
    /// Causale secondaria
    /// </summary>
    public short tb_causec { get; set; }

    /// <summary>
    /// Azione su Qta  Carichi per calcolo costo medio (carichi valorizzanti)
    /// </summary>
    public short tb_valoriz { get; set; }

    /// <summary>
    /// Gestione Contab. Analitica (D=dare MG A = avere MG E=dare CG, B=avere CG)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_testci { get; set; } = null!;

    /// <summary>
    /// Azione su  Valore Carichi per calcolo costo medio (carichi valorizzanti)
    /// </summary>
    public short tb_vvaloriz { get; set; }

    /// <summary>
    /// Costi in commesse light S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_comligh { get; set; } = null!;

    /// <summary>
    /// Causale mov. c.a. ddt e/o consumi di materiale (produz)
    /// </summary>
    public short tb_codcacadd { get; set; }

    /// <summary>
    /// Causale mov. c.a. rilevaz. costo lavorazioni (su carichi da prod)
    /// </summary>
    public short tb_codcacalv { get; set; }

    /// <summary>
    /// (S/N) S = escludi da giornale cronologico magazzino RSM
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rsmgiocron { get; set; } = null!;

    /// <summary>
    /// (&apos; &apos;/&apos;D&apos;/&apos;A&apos;) &apos; &apos;= Nessuna influenza/&apos;D&apos;=Costo in positivo/&apos;A&apos;=Storno di costo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flimpiant { get; set; } = null!;

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfin { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    [InverseProperty("km_causaleNavigation")]
    public virtual ICollection<keymag> keymags { get; set; } = new List<keymag>();
}
