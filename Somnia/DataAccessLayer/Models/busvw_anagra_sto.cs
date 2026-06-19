using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_anagra_sto
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int as_codanag { get; set; }

    public int an_conto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_tipo { get; set; } = null!;

    public int an_controp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_alleg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_persf { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_partite { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? an_contatt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_ultagg { get; set; }

    public short an_zona { get; set; }

    public short an_categ { get; set; }

    public short an_codese { get; set; }

    public short an_codpag { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_scont2 { get; set; }

    public short an_agente { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_banc1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_banc2 { get; set; }

    public int an_abi { get; set; }

    public int an_cab { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? an_rifriba { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_spinc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_bolli { get; set; } = null!;

    [StringLength(16)]
    [Unicode(false)]
    public string? an_numdic { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_datdic { get; set; }

    public short an_listino { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_vuoti { get; set; } = null!;

    public short an_valuta { get; set; }

    public short an_claprov { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_porto { get; set; }

    public short an_vett { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_fatt { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal an_fido { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_scaden { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? an_dtaper { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? an_dummy { get; set; }

    public short an_agente2 { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? an_kpccee2 { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? an_kpccee { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_flci { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? an_unmis { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_accperi { get; set; } = null!;

    public int an_codmast { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_blocco { get; set; } = null!;

    public short an_gcons { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? an_rifricd { get; set; }

    [StringLength(8)]
    [Unicode(false)]
    public string? an_rifrica { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_rating { get; set; }

    public short an_codbanc { get; set; }

    public short an_agcontrop { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy { get; set; } = null!;

    public short an_codntra { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_status { get; set; } = null!;

    public short an_codcana { get; set; }

    public short an_codtpbf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_perfatt { get; set; } = null!;

    public int an_contfatt { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? an_codnscol { get; set; }

    public short an_mesees1 { get; set; }

    public short an_mesees2 { get; set; }

    public short an_giofiss { get; set; }

    public short an_vett2 { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? an_numdicp { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_datdicp { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_scaddic { get; set; }

    [Column(TypeName = "money")]
    public decimal an_maxdic { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_opnome { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_gescon { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_perescon { get; set; }

    public int an_codanag { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string an_codpcon { get; set; } = null!;

    public int an_pcconto { get; set; }

    public int an_funzion { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string an_tipacq { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_cksegno { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_conprof { get; set; } = null!;

    public short an_totcron { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_contrsemp { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_manrip { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_percman { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_colbil { get; set; } = null!;

    public short an_voceirap { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_varirap { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_pervari { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_cosvend { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indiidd { get; set; }

    public short an_azcom { get; set; }

    public short an_ricmimp { get; set; }

    public short an_ricmpro { get; set; }

    public short an_stseimp { get; set; }

    public short an_stsepro { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_sosppr { get; set; } = null!;

    [StringLength(70)]
    [Unicode(false)]
    public string? an_iban { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_intragr { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indirap { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal an_indiiddsit { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime an_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime an_datfin { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Expr1 { get; set; }

    [StringLength(14)]
    [Unicode(false)]
    public string an_opzgest { get; set; } = null!;

    public short an_libint1 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_libstr1 { get; set; }

    public short an_codpaga2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? an_cin { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? an_prefiban { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string an_coddica { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string an_coddicv { get; set; } = null!;

    public short an_codtcdc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_privato { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_trating { get; set; } = null!;

    [StringLength(6)]
    [Unicode(false)]
    public string? an_codvfde { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_dtricdati { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_fldespdc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_ivainded { get; set; } = null!;

    [StringLength(14)]
    [Unicode(false)]
    public string? an_swift { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_tiporid { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? an_dtmandrid { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_webvis { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? an_coduffpa { get; set; }

    public short an_codpaga3 { get; set; }

    [Column(TypeName = "money")]
    public decimal an_codpagscagl1 { get; set; }

    [Column(TypeName = "money")]
    public decimal an_codpagscagl2 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_acuradi { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string? an_paepag { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla1 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla2 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla3 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla4 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string an_codcla5 { get; set; } = null!;

    public short an_agente3 { get; set; }

    public short an_agente4 { get; set; }

    public short an_agente5 { get; set; }

    public short an_codpagadet { get; set; }

    public short an_codpagadet2 { get; set; }

    public short an_codpagadet3 { get; set; }

    public int an_codnotaor { get; set; }

    public int an_codnotacons { get; set; }

    public int an_codnotafat { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? an_cognomerapp { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? an_nomerapp { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? an_codfisrapp { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? an_pwdlogin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_login { get; set; } = null!;

    [StringLength(17)]
    [Unicode(false)]
    public string? an_codeori { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_ckfe { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? an_contoweb { get; set; }

    public int an_versweb { get; set; }

    public short an_codtecn { get; set; }

    public int an_przstpoff { get; set; }

    public int an_przstpprev { get; set; }

    public int an_przstpimp { get; set; }

    public int an_przstpddte { get; set; }

    public int an_tipoprzstpoff { get; set; }

    public int an_tipoprzstpprev { get; set; }

    public int an_tipoprzstpimp { get; set; }

    public int an_tipoprzstpddte { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_criticocg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_clirevc { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string? an_turno { get; set; }

    public short an_clcerved { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_feescl { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? an_emailsdi { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy5 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_privacy6 { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? an_privacyscad { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_privacy2scad { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_privacy3scad { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_privacy4scad { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_privacy5scad { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_privacy6scad { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? an_fenumdoc { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? an_fenumddt { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? an_ceregfis { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? an_cereauff { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_cereanum { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? an_parivagi { get; set; }

    public int an_contogi { get; set; }

    [StringLength(23)]
    [Unicode(false)]
    public string? an_diprottel { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_lotteria { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_datacost { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string an_statoatt { get; set; } = null!;

    public int? an_codappa { get; set; }

    public short an_codcal { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string an_descr1 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? an_descr2 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_cereacapsoc { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? an_cereasocioun { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? an_cereastatoliq { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? an_indir { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? an_cap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_citta { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? an_prov { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_stato { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? an_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? an_pariva { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? an_telef { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? an_faxtlx { get; set; }

    public short Expr2 { get; set; }

    public short an_codling { get; set; }

    public int an_destdin { get; set; }

    public int an_destpag { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? an_note { get; set; }

    [Unicode(false)]
    public string? an_note2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? an_email { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? an_website { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_usaem { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? an_webuid { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_webpwd { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_sesso { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? an_datnasc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_citnasc { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? an_pronasc { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_stanasc { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? an_codfisest { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? an_cell { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_titolo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_persfg { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_profes { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_condom { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_tpsogiva { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string? an_codcomu { get; set; }

    public int an_destcorr { get; set; }

    public int an_destsedel { get; set; }

    public int an_destdomf { get; set; }

    public int an_destresan { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_siglaric { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? an_cognome { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? an_nome { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? an_codcomn { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_nazion1 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? an_nazion2 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? an_statofed { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string an_soggresi { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string an_omocodice { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string? an_estcodiso { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? an_estpariva { get; set; }

    public short an_codrtac { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? an_latitud { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? an_longitud { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? an_emailpec { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Expr3 { get; set; }

    public int an_numdip { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Expr4 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_dtiniatt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_dtcessaz { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? an_cbultagg { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string? an_codatec { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? an_desatec { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? as_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? as_datfin { get; set; }
}
