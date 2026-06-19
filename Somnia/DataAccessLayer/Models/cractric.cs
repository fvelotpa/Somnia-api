using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "car_codcracric")]
[Table("cractric")]
public partial class cractric
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività ricorrente
    /// </summary>
    [Key]
    public int car_codcracric { get; set; }

    /// <summary>
    /// Data inizio intervallo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime car_dataini { get; set; }

    /// <summary>
    /// Ora prevista
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal car_oraini { get; set; }

    /// <summary>
    /// Tipo fine: N=Nessuna, D=Dopo &apos;n&apos; occorrenze, E=Entro una data 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_tipofine { get; set; } = null!;

    /// <summary>
    /// Numero occorrenze di intervallo
    /// </summary>
    public int car_numocc { get; set; }

    /// <summary>
    /// Data fine intervallo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime car_datafine { get; set; }

    /// <summary>
    /// Ricorrenza: G=Giornaliera, S=Settimanale, M=Mensile, A=Annuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_ricorr { get; set; } = null!;

    /// <summary>
    /// Ricorrenza: O=Ogni &apos;n&apos; giorni, F=giorni Feriali
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_gricorr { get; set; } = null!;

    /// <summary>
    /// Numero occorrenze di intervallo giornaliero
    /// </summary>
    public int car_gnumocc { get; set; }

    /// <summary>
    /// Numero occorrenze di intervallo settimanale
    /// </summary>
    public int car_snumocc { get; set; }

    /// <summary>
    /// Ogni lunedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_slun { get; set; } = null!;

    /// <summary>
    /// Ogni martedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_smar { get; set; } = null!;

    /// <summary>
    /// Ogni mercoledì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_smer { get; set; } = null!;

    /// <summary>
    /// Ogni giovedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_sgio { get; set; } = null!;

    /// <summary>
    /// Ogni venerdì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_sven { get; set; } = null!;

    /// <summary>
    /// Ogni sabato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_ssab { get; set; } = null!;

    /// <summary>
    /// Ogni domenica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_sdom { get; set; } = null!;

    /// <summary>
    /// Ricorrenza: O=Ogni &apos;n&apos; mesi, G=Giorno del mese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_mricorr { get; set; } = null!;

    /// <summary>
    /// Giorno del mese
    /// </summary>
    public int car_mgg { get; set; }

    /// <summary>
    /// Ogni quanti mesi creare l&apos;attività
    /// </summary>
    public int car_mmesi { get; set; }

    /// <summary>
    /// Primo, secondo, terzo, quarto, ultima occorrenza del giorno nel mese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_mseqocc { get; set; } = null!;

    /// <summary>
    /// Giorno della settimana
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_mggocc { get; set; } = null!;

    /// <summary>
    /// Ogni quanti mesi creare l&apos;attività
    /// </summary>
    public int car_mmesiocc { get; set; }

    /// <summary>
    /// Ogni quanti anni creare l&apos;attività
    /// </summary>
    public int car_aanni { get; set; }

    /// <summary>
    /// Ricorrenza: O=Ogni &apos;n&apos; anni, D=Data
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_aricorr { get; set; } = null!;

    /// <summary>
    /// Mese nel quale creare l&apos;attività
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string car_amese { get; set; } = null!;

    /// <summary>
    /// Giorno nel quale creare l&apos;attività
    /// </summary>
    public int car_agiorno { get; set; }

    /// <summary>
    /// Primo, secondo, terzo, quarto, ultima occorrenza del giorno nel mese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_aseqocc { get; set; } = null!;

    /// <summary>
    /// Giorno della settimana
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string car_aggocc { get; set; } = null!;

    /// <summary>
    /// Mese in cui creare l&apos;attività
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string car_amesiocc { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? car_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? car_opnome { get; set; }
}
