using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "efr_idelab", "efr_progr")]
[Table("efrighe")]
public partial class efrighe
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// N° elaborazione
    /// </summary>
    [Key]
    public int efr_idelab { get; set; }

    [Key]
    public int efr_progr { get; set; }

    /// <summary>
    /// Conto Cliente o Fornitore
    /// </summary>
    public int efr_conto { get; set; }

    /// <summary>
    /// Conto c/f se spt_formato = &apos;B&apos; altrimenti an_pariva o an_codfis se spt_formato = &apos;A&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? efr_descr1 { get; set; }

    /// <summary>
    /// Conto c/f se spt_formato = &apos;B&apos; altrimenti an_pariva o an_codfis se spt_formato = &apos;A&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? efr_descr2 { get; set; }

    /// <summary>
    /// Conto c/f se spt_formato = &apos;B&apos; altrimenti an_pariva o an_codfis se spt_formato = &apos;A&apos;
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? efr_codfis { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? efr_pariva { get; set; }

    /// <summary>
    /// Indirizzo - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? efr_indir { get; set; }

    /// <summary>
    /// Indirizzo - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? efr_cap { get; set; }

    /// <summary>
    /// Conto c/f se spt_formato = &apos;B&apos; altrimenti an_pariva o an_codfis se spt_formato = &apos;A&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? efr_citta { get; set; }

    /// <summary>
    /// Conto c/f se spt_formato = &apos;B&apos; altrimenti an_pariva o an_codfis se spt_formato = &apos;A&apos;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? efr_prov { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? efr_stato { get; set; }

    /// <summary>
    /// Cognome - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? efr_cognome { get; set; }

    /// <summary>
    /// Nome - dati anagrafici persona fisica non residente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? efr_nome { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? efr_persfg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? efr_numdocex { get; set; }

    /// <summary>
    /// Codice Causale
    /// </summary>
    public short efr_codcauc { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short efr_codciva { get; set; }

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? efr_datreg { get; set; }

    /// <summary>
    /// Numero registrazione
    /// </summary>
    public int efr_numreg { get; set; }

    /// <summary>
    /// Tipo registro iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string efr_tregiva { get; set; } = null!;

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string efr_darave { get; set; } = null!;

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? efr_datdoc { get; set; }

    /// <summary>
    /// Sere documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string efr_alfdoc { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int efr_numdoc { get; set; }

    /// <summary>
    /// Imponibile (negativo se mov. avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal efr_imponib { get; set; }

    /// <summary>
    /// Importo (in negativo i mov. in avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal efr_importo { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? efr_idinvio { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? efr_nomefile { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? efr_ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string efr_opnome { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string efr_md5 { get; set; } = null!;

    /// <summary>
    /// Progressivo univoco attribuito al file xml generato che viene restituito dall&apos;Agenzia delle Entrate
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? efr_idfileinvio { get; set; }

    /// <summary>
    /// Posizione della fattura all&apos;interno del file
    /// </summary>
    public int efr_posizinvio { get; set; }

    /// <summary>
    /// ID del file da rettificare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? efr_idfilerettif { get; set; }

    /// <summary>
    /// Posizione della fattura all&apos;interno del file che si vuole rettificare
    /// </summary>
    public int efr_posizrettif { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public int efr_annpar { get; set; }

    /// <summary>
    /// Serie partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string efr_alfpar { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    public int efr_numpar { get; set; }

    /// <summary>
    /// Tipo registrazione (nuova/modificata/cancellata)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string efr_tipo { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string efr_tipodoc { get; set; } = null!;

    /// <summary>
    /// Natura IVA
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string efr_natura { get; set; } = null!;

    /// <summary>
    /// Riga registrazione
    /// </summary>
    public int efr_riga { get; set; }

    /// <summary>
    /// Numero registro
    /// </summary>
    public short efr_nregiva { get; set; }

    /// <summary>
    /// Indirizzo stabile organizzazione
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? efr_stabindir { get; set; }

    /// <summary>
    /// CAP stabile organizzazione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? efr_stabcap { get; set; }

    /// <summary>
    /// Città/comune/località stabile organizzazione
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? efr_stabcitta { get; set; }

    /// <summary>
    /// Provincia stabile organizzazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? efr_stabprov { get; set; }

    /// <summary>
    /// Stato stabile organizzazione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? efr_stabstato { get; set; }

    /// <summary>
    /// Stato rappresentante fiscale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? efr_rappstato { get; set; }

    /// <summary>
    /// Codice identificativo rappresentante fiscale
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? efr_rappcodice { get; set; }

    /// <summary>
    /// Nome rappresentante fiscale
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? efr_rappnome { get; set; }

    /// <summary>
    /// Cognome rappresentante fiscale
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? efr_rappcognome { get; set; }

    /// <summary>
    /// Denominazione rappresentante fiscale
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? efr_rappdenom { get; set; }

    /// <summary>
    /// Percentuale di detraibilità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal efr_detraibile { get; set; }

    /// <summary>
    /// Importi riferiti a spese deducibili
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string efr_deducibile { get; set; } = null!;

    /// <summary>
    /// Esigibilità IVA
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string efr_esigibilita { get; set; } = null!;
}
